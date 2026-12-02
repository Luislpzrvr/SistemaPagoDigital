using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class RecargaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RecargaController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == usuario.Id);

            if (cuenta == null)
            {
                return NotFound();
            }

            var recargas = await _context.Recargas
                .Where(r => r.CuentaId == cuenta.Id)
                .OrderByDescending(r => r.Fecha)
                .ToListAsync();

            return View(recargas);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(decimal monto)
        {
            if (monto <= 0)
            {
                ModelState.AddModelError(
                    "",
                    "El monto debe ser mayor que cero.");

                return View();
            }

            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == usuario.Id);

            if (cuenta == null)
            {
                return NotFound();
            }

            var recarga = new Recarga
            {
                CuentaId = cuenta.Id,
                Monto = monto,
                Estado = "Aprobada",
                Fecha = DateTime.Now
            };

            cuenta.Saldo += monto;
            cuenta.FechaUltimaActualizacion =
                DateTime.Now;

            _context.Recargas.Add(recarga);

            _context.Movimientos.Add(
                new Movimiento
                {
                    CuentaId = cuenta.Id,
                    Tipo = TipoMovimiento.Credito,
                    Monto = monto,
                    SaldoResultante = cuenta.Saldo,
                    Fecha = DateTime.Now,
                    Descripcion = "Recarga de saldo"
                });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}