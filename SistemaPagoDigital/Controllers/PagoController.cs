using System.Data.Common;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;
using SistemaPagoDigital.ViewModels;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class PagoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IDataProtectionProvider _proteccion;
        private readonly ILogger<PagoController> _logger;

        public PagoController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            IDataProtectionProvider proteccion,
            ILogger<PagoController> logger)
        {
            _context = context;
            _userManager = userManager;
            _proteccion = proteccion;
            _logger = logger;
        }

        // Estos son los datos del cobro que el cliente aceptará.
        private sealed record CobroRevisado(
            int Id,
            string Codigo,
            string ConductorId,
            decimal Monto,
            string Descripcion);

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var clienteId = _userManager.GetUserId(User);

            if (clienteId == null)
            {
                return Challenge();
            }

            var pagos = await _context.Pagos
                .AsNoTracking()
                .Include(p => p.Cobro)
                .Where(p => p.ClienteId == clienteId)
                .OrderByDescending(p => p.FechaPago)
                .ToListAsync();

            return View(pagos);
        }

        [HttpGet]
        public IActionResult Pagar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ConsultaCobros")]
        public async Task<IActionResult> Consultar(string? codigoVerificacion)
        {
            var clienteId = _userManager.GetUserId(User);

            if (clienteId == null)
            {
                return Challenge();
            }

            var codigo = codigoVerificacion?.Trim();

            if (codigo == null ||
                codigo.Length != 6 ||
                !codigo.All(caracter => caracter >= '0' && caracter <= '9'))
            {
                return MostrarError("Ingresá un código de exactamente 6 dígitos.");
            }

            try
            {
                var ahora = DateTime.Now;

                var coincidencias = await _context.Cobros
                    .AsNoTracking()
                    .Where(c => c.CodigoVerificacion == codigo
                             && c.Estado == "Pendiente"
                             && c.FechaExpiracion > ahora)
                    .Select(c => new
                    {
                        c.Id,
                        c.ConductorId,
                        c.Monto,
                        c.Descripcion,
                        NombreConductor = c.Conductor.NombreCompleto
                    })
                    .Take(2)
                    .ToListAsync();

                // En la base actual todavía podrían existir códigos duplicados.
                // Solo se puede presentar un cobro identificado sin ambigüedad.
                if (coincidencias.Count != 1)
                {
                    return MostrarError("El código no está disponible para pagar.");
                }

                var cobro = coincidencias[0];

                if (cobro.ConductorId == clienteId)
                {
                    _logger.LogWarning(
                        "El usuario {ClienteId} intentó consultar un cobro propio {CobroId}.",
                        clienteId, cobro.Id);

                    return MostrarError("El código no está disponible para pagar.");
                }

                var revision = new CobroRevisado(
                    cobro.Id,
                    codigo,
                    cobro.ConductorId,
                    cobro.Monto,
                    cobro.Descripcion);

                var protector = CrearProtector(clienteId);

                var modelo = new RevisionPagoViewModel
                {
                    NombreConductor = cobro.NombreConductor,
                    Descripcion = cobro.Descripcion,
                    Monto = cobro.Monto,
                    Confirmacion = protector.Protect(
                        JsonSerializer.Serialize(revision))
                };

                return View("Revisar", modelo);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Error al consultar un cobro.");

                return MostrarError(
                    "No se pudo consultar el cobro. Intentá nuevamente.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(string? confirmacion)
        {
            var clienteId = _userManager.GetUserId(User);

            if (clienteId == null)
            {
                return Challenge();
            }

            if (string.IsNullOrWhiteSpace(confirmacion))
            {
                return MostrarError("Primero debés consultar el código del cobro.");
            }

            CobroRevisado? revision;

            try
            {
                var protector = CrearProtector(clienteId);
                var contenido = protector.Unprotect(confirmacion);
                revision = JsonSerializer.Deserialize<CobroRevisado>(contenido);
            }
            catch (Exception ex) when (
                ex is CryptographicException || ex is JsonException)
            {
                return MostrarError(
                    "La confirmación no es válida. Volvé a consultar el código.");
            }

            if (revision == null)
            {
                return MostrarError("Volvé a consultar el código del cobro.");
            }

            try
            {
                await using var transaccion =
                    await _context.Database.BeginTransactionAsync();

                var conductor = await _userManager.FindByIdAsync(
                    revision.ConductorId);

                if (revision.ConductorId == clienteId ||
                    conductor == null ||
                    !await _userManager.IsInRoleAsync(conductor, Roles.Conductor))
                {
                    _logger.LogWarning(
                        "Pago rechazado por beneficiario inválido. " +
                        "Cliente {ClienteId}, cobro {CobroId}.",
                        clienteId, revision.Id);

                    return MostrarError("Este cobro no se puede pagar.");
                }

                var ahora = DateTime.Now;

                // Solo una confirmación puede efectuar esta transición.
                // Si falla cualquier paso posterior, la transacción la revierte.
                var cobrosActualizados = await _context.Cobros
                    .Where(c => c.Id == revision.Id
                             && c.CodigoVerificacion == revision.Codigo
                             && c.ConductorId == revision.ConductorId
                             && c.Monto == revision.Monto
                             && c.Descripcion == revision.Descripcion
                             && c.Monto > 0
                             && c.Estado == "Pendiente"
                             && c.FechaExpiracion > ahora)
                    .ExecuteUpdateAsync(cambios => cambios
                        .SetProperty(c => c.Estado, "Pagado"));

                if (cobrosActualizados != 1)
                {
                    return MostrarError(
                        "El cobro venció, cambió o ya fue procesado. " +
                        "Revisá tus pagos antes de intentarlo otra vez.");
                }

                var cuentaCliente = await _context.Cuentas
                    .SingleOrDefaultAsync(c => c.UsuarioId == clienteId);

                var cuentaConductor = await _context.Cuentas
                    .SingleOrDefaultAsync(c => c.UsuarioId == revision.ConductorId);

                if (cuentaCliente == null || cuentaConductor == null)
                {
                    return MostrarError(
                        "No se pudo localizar una de las cuentas del pago.");
                }

                if (cuentaCliente.Saldo < revision.Monto)
                {
                    ViewData["MostrarRecarga"] = true;

                    return MostrarError(
                        "Saldo insuficiente. Podés recargar tu cuenta y " +
                        "volver a consultar el cobro mientras siga vigente.");
                }

                cuentaCliente.Saldo -= revision.Monto;
                cuentaConductor.Saldo += revision.Monto;

                cuentaCliente.FechaUltimaActualizacion = ahora;
                cuentaConductor.FechaUltimaActualizacion = ahora;

                _context.Pagos.Add(new Pago
                {
                    CobroId = revision.Id,
                    ClienteId = clienteId,
                    Monto = revision.Monto,
                    FechaPago = ahora,
                    ValidadoPorConductor = false
                });

                _context.Movimientos.Add(new Movimiento
                {
                    CuentaId = cuentaCliente.Id,
                    Tipo = TipoMovimiento.Debito,
                    Monto = revision.Monto,
                    SaldoResultante = cuentaCliente.Saldo,
                    Fecha = ahora,
                    Descripcion = $"Pago de cobro #{revision.Id}"
                });

                _context.Movimientos.Add(new Movimiento
                {
                    CuentaId = cuentaConductor.Id,
                    Tipo = TipoMovimiento.Credito,
                    Monto = revision.Monto,
                    SaldoResultante = cuentaConductor.Saldo,
                    Fecha = ahora,
                    Descripcion = $"Cobro recibido #{revision.Id}"
                });

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                TempData["Success"] = "Pago realizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Conflicto de saldo al confirmar el cobro {CobroId}.",
                    revision.Id);

                return MostrarError(
                    "El saldo de una cuenta cambió durante la operación. " +
                    "Consultá el cobro nuevamente.");
            }
            catch (Exception ex) when (
                ex is DbUpdateException || ex is DbException)
            {
                _logger.LogError(
                    ex,
                    "Error de base de datos al confirmar el cobro {CobroId}.",
                    revision.Id);

                return MostrarError(
                    "No se pudo confirmar el resultado. " +
                    "Revisá Mis pagos antes de volver a intentarlo.");
            }
        }

        private IDataProtector CrearProtector(string clienteId)
        {
            return _proteccion
                .CreateProtector("SistemaPagoDigital.ConfirmacionPago.v1")
                .CreateProtector(clienteId);
        }

        private IActionResult MostrarError(string mensaje)
        {
            ModelState.AddModelError(string.Empty, mensaje);
            return View("Pagar");
        }
    }
}
