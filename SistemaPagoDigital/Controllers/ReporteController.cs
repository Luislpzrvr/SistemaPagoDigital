using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;
using SistemaPagoDigital.Services;
using SistemaPagoDigital.ViewModels;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Conductor)]
    public class ReporteController : Controller
    {
        private readonly AppDbContext _context;

        private readonly UserManager<ApplicationUser>
            _userManager;

        public ReporteController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index([FromServices] ServicioCobros servicio)
        {
            var conductor =
                await _userManager.GetUserAsync(User);

            if (conductor == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            await servicio.ExpirarAsync(conductor.Id, HttpContext.RequestAborted);

            var cobros = await _context.Cobros
                .Where(c =>
                    c.ConductorId ==
                    conductor.Id)
                .ToListAsync();

            var pagos = await _context.Pagos
                .Include(p => p.Cliente)
                .Include(p => p.Cobro)
                .Where(p =>
                    p.Cobro.ConductorId ==
                    conductor.Id)
                .OrderByDescending(
                    p => p.FechaPago)
                .ToListAsync();

            var hoy = DateTime.Today;

            var inicioSemana =
                hoy.AddDays(
                    -(int)hoy.DayOfWeek);

            var inicioMes =
                new DateTime(
                    hoy.Year,
                    hoy.Month,
                    1);

            var model =
                new ReporteViewModel
                {
                    Pendientes =
                        cobros.Count(
                            c => c.Estado ==
                                 "Pendiente"),

                    Pagados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Pagado"),

                    Validados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Validado"),

                    Expirados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Expirado"),

                    Cancelados = cobros.Count(c => c.Estado == "Cancelado"),

                    IngresosHoy =
                        pagos
                        .Where(
                            p =>
                                p.FechaPago.Date ==
                                hoy)
                        .Sum(
                            p => p.Monto),

                    IngresosSemana =
                        pagos
                        .Where(
                            p =>
                                p.FechaPago >=
                                inicioSemana)
                        .Sum(
                            p => p.Monto),

                    IngresosMes =
                        pagos
                        .Where(
                            p =>
                                p.FechaPago >=
                                inicioMes)
                        .Sum(
                            p => p.Monto),

                    IngresosTotales =
                        pagos.Sum(
                            p => p.Monto),

                    Pagos =
                        pagos.Select(
                            p =>
                                new PagoDetalleViewModel
                                {
                                    PagoId =
                                        p.Id,

                                    CobroId =
                                        p.CobroId,

                                    ClienteEmail =
                                        p.Cliente.Email
                                        ?? "",

                                    Monto =
                                        p.Monto,

                                    FechaPago =
                                        p.FechaPago,

                                    Validado =
                                        p.ValidadoPorConductor
                                })
                        .ToList()
                };

            return View(model);
        }
    }
}
