using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;
using SistemaPagoDigital.Services;
using SistemaPagoDigital.ViewModels;

namespace SistemaPagoDigital.Controllers;

[Authorize(Roles = Roles.Conductor)]
[AutoValidateAntiforgeryToken]
public class CobroController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ServicioCobros _servicio;
    private readonly ILogger<CobroController> _logger;

    public CobroController(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        ServicioCobros servicio,
        ILogger<CobroController> logger)
    {
        _context = context;
        _userManager = userManager;
        _servicio = servicio;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var conductorId = _userManager.GetUserId(User);
        if (conductorId == null)
        {
            return Challenge();
        }

        await _servicio.ExpirarAsync(conductorId, HttpContext.RequestAborted);

        var cobros = await _context.Cobros
            .AsNoTracking()
            .Where(c => c.ConductorId == conductorId)
            .OrderByDescending(c => c.FechaCreacion)
            .ThenByDescending(c => c.Id)
            .ToListAsync();

        return View(cobros);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new CrearCobroViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearCobroViewModel modelo)
    {
        var conductorId = _userManager.GetUserId(User);
        if (conductorId == null)
        {
            return Challenge();
        }

        if (modelo.Monto is decimal monto && decimal.Round(monto, 2) != monto)
        {
            ModelState.AddModelError(nameof(modelo.Monto), "Usá como máximo dos decimales.");
        }

        if (!ModelState.IsValid || !modelo.Monto.HasValue)
        {
            return View(modelo);
        }

        try
        {
            var creado = await _servicio.CrearAsync(
                conductorId, modelo.Monto.Value, modelo.Descripcion.Trim());

            if (creado)
            {
                TempData["Success"] = "Cobro creado. Compartí el código con el cliente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "No se encontró un código libre. Intentá nuevamente.");
        }
        catch (Exception error) when (error is DbException || error is DbUpdateException)
        {
            _logger.LogError(error, "Error al guardar el cobro.");
            ModelState.AddModelError("", "Revisá Mis cobros antes de volver a intentarlo.");
        }

        return View(modelo);
    }

    [HttpPost]
    public async Task<IActionResult> Cancelar(int id)
    {
        var conductorId = _userManager.GetUserId(User);
        if (conductorId == null)
        {
            return Challenge();
        }

        try
        {
            if (await _servicio.CancelarAsync(id, conductorId))
            {
                TempData["Success"] = "Cobro cancelado.";
            }
            else
            {
                TempData["Error"] = "Solo podés cancelar un cobro propio, pendiente y vigente.";
            }
        }
        catch (DbException error)
        {
            _logger.LogError(error, "Error al cancelar el cobro {CobroId}.", id);
            TempData["Error"] = "Revisá el estado del cobro antes de volver a intentarlo.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Validar(int id)
    {
        var conductorId = _userManager.GetUserId(User);
        if (conductorId == null)
        {
            return Challenge();
        }

        try
        {
            var pago = await _context.Pagos
                .Include(p => p.Cobro)
                .FirstOrDefaultAsync(p => p.CobroId == id
                    && p.Cobro.ConductorId == conductorId
                    && p.Cobro.Estado == "Pagado");

            if (pago == null)
            {
                TempData["Error"] = "Solo podés validar un cobro propio que figure como pagado.";
                return RedirectToAction(nameof(Index));
            }

            pago.Cobro.Estado = "Validado";
            pago.ValidadoPorConductor = true;
            pago.FechaValidacion = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Pago validado correctamente.";
        }
        catch (Exception error) when (error is DbException || error is DbUpdateException)
        {
            _logger.LogError(error, "Error al validar el cobro {CobroId}.", id);
            TempData["Error"] = "Revisá el estado del pago antes de volver a intentarlo.";
        }

        return RedirectToAction(nameof(Index));
    }
}
