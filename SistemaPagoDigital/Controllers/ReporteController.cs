using System.Text;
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

        public async Task<IActionResult> Index(
            DateTime? fechaInicio,
            DateTime? fechaFin,
            [FromServices] ServicioCobros servicio)
        {
            var conductor =
                await _userManager.GetUserAsync(User);

            if (conductor == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            await servicio.ExpirarAsync(
                conductor.Id,
                HttpContext.RequestAborted);

            var cobrosQuery = _context.Cobros
                .Where(c =>
                    c.ConductorId ==
                    conductor.Id);

            var pagosQuery = _context.Pagos
                .Include(p => p.Cliente)
                .Include(p => p.Cobro)
                .Where(p =>
                    p.Cobro.ConductorId ==
                    conductor.Id);

            if (fechaInicio.HasValue)
            {
                cobrosQuery = cobrosQuery
                    .Where(c =>
                        c.FechaCreacion >=
                        fechaInicio.Value);

                pagosQuery = pagosQuery
                    .Where(p =>
                        p.FechaPago >=
                        fechaInicio.Value);
            }

            if (fechaFin.HasValue)
            {
                var fin =
                    fechaFin.Value.Date
                    .AddDays(1)
                    .AddTicks(-1);

                cobrosQuery = cobrosQuery
                    .Where(c =>
                        c.FechaCreacion <= fin);

                pagosQuery = pagosQuery
                    .Where(p =>
                        p.FechaPago <= fin);
            }

            var cobros =
                await cobrosQuery.ToListAsync();

            var pagos =
                await pagosQuery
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
                    FechaInicio = fechaInicio,
                    FechaFin = fechaFin,

                    Pendientes =
                        cobros.Count(
                            c => c.Estado == "Pendiente"),

                    Pagados =
                        cobros.Count(
                            c => c.Estado == "Pagado"),

                    Validados =
                        cobros.Count(
                            c => c.Estado == "Validado"),

                    Expirados =
                        cobros.Count(
                            c => c.Estado == "Expirado"),

                    Cancelados =
                        cobros.Count(
                            c => c.Estado == "Cancelado"),

                    IngresosHoy =
                        pagos.Where(
                            p => p.FechaPago.Date == hoy)
                        .Sum(p => p.Monto),

                    IngresosSemana =
                        pagos.Where(
                            p => p.FechaPago >= inicioSemana)
                        .Sum(p => p.Monto),

                    IngresosMes =
                        pagos.Where(
                            p => p.FechaPago >= inicioMes)
                        .Sum(p => p.Monto),

                    IngresosTotales =
                        pagos.Sum(
                            p => p.Monto),

                    Pagos =
                        pagos.Select(
                            p =>
                            new PagoDetalleViewModel
                            {
                                PagoId = p.Id,
                                CobroId = p.CobroId,
                                ClienteEmail =
                                    p.Cliente.Email ?? "",
                                Monto = p.Monto,
                                FechaPago = p.FechaPago,
                                Validado =
                                    p.ValidadoPorConductor
                            })
                        .ToList()
                };

            return View(model);
        }

        public async Task<FileResult> ExportarCsv(
            DateTime? fechaInicio,
            DateTime? fechaFin)
        {
            var conductor =
                await _userManager.GetUserAsync(User);

            var pagosQuery = _context.Pagos
                .Include(p => p.Cliente)
                .Include(p => p.Cobro)
                .Where(p =>
                    p.Cobro.ConductorId ==
                    conductor!.Id);

            if (fechaInicio.HasValue)
            {
                pagosQuery = pagosQuery
                    .Where(
                        p => p.FechaPago >=
                             fechaInicio.Value);
            }

            if (fechaFin.HasValue)
            {
                var fin =
                    fechaFin.Value.Date
                    .AddDays(1)
                    .AddTicks(-1);

                pagosQuery = pagosQuery
                    .Where(
                        p => p.FechaPago <= fin);
            }

            var pagos = await pagosQuery
                .ToListAsync();

            var csv =
                new StringBuilder();

            csv.AppendLine(
                "Pago,Cobro,Cliente,Monto,Fecha,Validado");

            foreach (var pago in pagos)
            {
                csv.AppendLine(
                    $"{pago.Id}," +
                    $"{pago.CobroId}," +
                    $"{pago.Cliente.Email}," +
                    $"{pago.Monto}," +
                    $"{pago.FechaPago:yyyy-MM-dd HH:mm:ss}," +
                    $"{(pago.ValidadoPorConductor ? "Si" : "No")}");
            }

            return File(
                Encoding.UTF8.GetBytes(
                    csv.ToString()),
                "text/csv",
                $"Reporte_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }
    }
}