using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;
using SistemaPagoDigital.ViewModels;

namespace SistemaPagoDigital.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser>
            _userManager;

        public DashboardController(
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

            if (await _userManager.IsInRoleAsync(
                usuario,
                Roles.Cliente))
            {
                return RedirectToAction(
                    nameof(Cliente));
            }

            if (await _userManager.IsInRoleAsync(
                usuario,
                Roles.Conductor))
            {
                return RedirectToAction(
                    nameof(Conductor));
            }

            return RedirectToAction(
                "Index",
                "Home");
        }

        [Authorize(Roles = Roles.Cliente)]
        public async Task<IActionResult> Cliente()
        {
            var usuario =
                await _userManager.GetUserAsync(User);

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

            var movimientos =
                await _context.Movimientos
                .Where(
                    m => m.CuentaId == cuenta.Id)
                .OrderByDescending(
                    m => m.Fecha)
                .Take(5)
                .ToListAsync();

            var pagos =
                await _context.Pagos
                .Include(p => p.Cobro)
                .Where(
                    p => p.ClienteId ==
                         usuario.Id)
                .OrderByDescending(
                    p => p.FechaPago)
                .Take(5)
                .ToListAsync();

            var totalRecargas =
                await _context.Recargas
                .Where(
                    r => r.CuentaId ==
                         cuenta.Id)
                .SumAsync(
                    r => (decimal?)r.Monto)
                ?? 0;

            var totalPagos =
                await _context.Pagos
                .Where(
                    p => p.ClienteId ==
                         usuario.Id)
                .SumAsync(
                    p => (decimal?)p.Monto)
                ?? 0;

            var model =
                new DashboardViewModel
                {
                    SaldoActual =
                        cuenta.Saldo,

                    TotalRecargas =
                        totalRecargas,

                    TotalPagos =
                        totalPagos,

                    Movimientos =
                        movimientos
                        .Select(
                            m =>
                            new DashboardMovimientoViewModel
                            {
                                Fecha = m.Fecha,
                                Tipo =
                                    m.Tipo.ToString(),
                                Monto = m.Monto,
                                Descripcion =
                                    m.Descripcion
                            })
                        .ToList(),

                    Pagos =
                        pagos
                        .Select(
                            p =>
                            new DashboardPagoViewModel
                            {
                                Fecha =
                                    p.FechaPago,
                                Monto =
                                    p.Monto,
                                Descripcion =
                                    p.Cobro
                                    .Descripcion
                            })
                        .ToList()
                };

            return View(model);
        }

        [Authorize(Roles = Roles.Conductor)]
        public async Task<IActionResult> Conductor()
        {
            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cobros =
                await _context.Cobros
                .Where(
                    c => c.ConductorId ==
                         usuario.Id)
                .ToListAsync();

            var ingresos =
                await _context.Pagos
                .Include(p => p.Cobro)
                .Where(
                    p => p.Cobro.ConductorId ==
                         usuario.Id)
                .SumAsync(
                    p => (decimal?)p.Monto)
                ?? 0;

            var model =
                new DashboardViewModel
                {
                    CobrosPendientes =
                        cobros.Count(
                            c => c.Estado ==
                                 "Pendiente"),

                    CobrosPagados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Pagado"),

                    CobrosValidados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Validado"),

                    IngresosTotales =
                        ingresos
                };

            return View(model);
        }
    }
}