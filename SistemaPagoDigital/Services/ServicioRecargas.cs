using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Services
{
    public class ServicioRecargas
    {
        private readonly AppDbContext _context;

        public ServicioRecargas(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RecargarAsync(
            string usuarioId,
            decimal monto)
        {
            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == usuarioId);

            if (cuenta == null)
            {
                return false;
            }

            cuenta.Saldo += monto;

            cuenta.FechaUltimaActualizacion =
                DateTime.Now;

            _context.Recargas.Add(
                new Recarga
                {
                    CuentaId = cuenta.Id,
                    Monto = monto,
                    Estado = "Aprobada",
                    Fecha = DateTime.Now
                });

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

            return true;
        }
    }
}