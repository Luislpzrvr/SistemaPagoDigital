using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class PagoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PagoController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var pagos = await _context.Pagos
                .Include(p => p.Cobro)
                .Where(p => p.ClienteId == usuario.Id)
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
        public async Task<IActionResult> Pagar(
            string codigoVerificacion)
        {
            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cuentaCliente = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == usuario.Id);

            if (cuentaCliente == null)
            {
                TempData["Error"] =
                    "No existe una cuenta asociada.";

                return View();
            }

            var cobro = await _context.Cobros
                .FirstOrDefaultAsync(
                    c => c.CodigoVerificacion ==
                         codigoVerificacion);

            if (cobro == null)
            {
                TempData["Error"] =
                    "Código inválido.";

                return View();
            }

            if (cobro.Estado != "Pendiente")
            {
                TempData["Error"] =
                    "Este código ya fue utilizado.";

                return View();
            }

            if (cobro.FechaExpiracion < DateTime.Now)
            {
                cobro.Estado = "Expirado";

                await _context.SaveChangesAsync();

                TempData["Error"] =
                    "El código ha expirado.";

                return View();
            }

            if (cuentaCliente.Saldo < cobro.Monto)
            {
                TempData["Error"] =
                    "Saldo insuficiente.";

                return View();
            }

            var cuentaConductor =
                await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId ==
                         cobro.ConductorId);

            if (cuentaConductor == null)
            {
                TempData["Error"] =
                    "El conductor no tiene cuenta registrada.";

                return View();
            }

            using var transaction =
                await _context.Database
                .BeginTransactionAsync();

            try
            {
                cuentaCliente.Saldo -= cobro.Monto;
                cuentaCliente
                    .FechaUltimaActualizacion =
                    DateTime.Now;

                cuentaConductor.Saldo += cobro.Monto;
                cuentaConductor
                    .FechaUltimaActualizacion =
                    DateTime.Now;

                cobro.Estado = "Pagado";

                var pago = new Pago
                {
                    CobroId = cobro.Id,
                    ClienteId = usuario.Id,
                    Monto = cobro.Monto,
                    FechaPago = DateTime.Now,
                    ValidadoPorConductor = false,
                    FechaValidacion = null
                };

                _context.Pagos.Add(pago);

                _context.Movimientos.Add(
                    new Movimiento
                    {
                        CuentaId = cuentaCliente.Id,
                        Tipo = TipoMovimiento.Debito,
                        Monto = cobro.Monto,
                        SaldoResultante =
                            cuentaCliente.Saldo,
                        Fecha = DateTime.Now,
                        Descripcion =
                            $"Pago de cobro #{cobro.Id}"
                    });

                _context.Movimientos.Add(
                    new Movimiento
                    {
                        CuentaId = cuentaConductor.Id,
                        Tipo = TipoMovimiento.Credito,
                        Monto = cobro.Monto,
                        SaldoResultante =
                            cuentaConductor.Saldo,
                        Fecha = DateTime.Now,
                        Descripcion =
                            $"Cobro recibido #{cobro.Id}"
                    });

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Pago realizado correctamente.";

                return RedirectToAction(
                    nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Error procesando el pago.";

                return View();
            }
        }
    }
}