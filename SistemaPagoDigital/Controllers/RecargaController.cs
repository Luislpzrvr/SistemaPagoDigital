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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);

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
            if (!ModelState.IsValid)
            {
                return View();
            }

            if (monto < 1m || monto > 500000m)
            {
                ModelState.AddModelError(
                    nameof(monto),
                    "El monto de la recarga debe estar entre ₡1 y ₡500.000.");

                return View();
            }

            if (decimal.Round(monto, 2) != monto)
            {
                ModelState.AddModelError(
                    nameof(monto),
                    "El monto de la recarga admite hasta dos decimales.");

                return View();
            }

            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);

            if (cuenta == null)
            {
                return NotFound();
            }

            var fechaRecarga = DateTime.Now;

            var recarga = new Recarga
            {
                CuentaId = cuenta.Id,
                Monto = monto,
                Estado = "Aprobada",
                Fecha = fechaRecarga
            };

            cuenta.Saldo += monto;
            cuenta.FechaUltimaActualizacion = fechaRecarga;

            var movimiento = new Movimiento
            {
                CuentaId = cuenta.Id,
                Tipo = TipoMovimiento.Credito,
                Monto = monto,
                SaldoResultante = cuenta.Saldo,
                Fecha = fechaRecarga,
                Descripcion = "Recarga de saldo"
            };

            _context.Recargas.Add(recarga);
            _context.Movimientos.Add(movimiento);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}