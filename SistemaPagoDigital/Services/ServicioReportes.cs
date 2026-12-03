using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.ViewModels;

namespace SistemaPagoDigital.Services
{
    public class ServicioReportes
    {
        private readonly AppDbContext _context;

        public ServicioReportes(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReporteViewModel>
            GenerarReporteAsync(
                string conductorId)
        {
            var cobros =
                await _context.Cobros
                .Where(
                    c => c.ConductorId ==
                         conductorId)
                .ToListAsync();

            var pagos =
                await _context.Pagos
                .Include(p => p.Cliente)
                .Include(p => p.Cobro)
                .Where(
                    p => p.Cobro.ConductorId ==
                         conductorId)
                .ToListAsync();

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

                    Cancelados =
                        cobros.Count(
                            c => c.Estado ==
                                 "Cancelado"),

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

            return model;
        }
    }
}