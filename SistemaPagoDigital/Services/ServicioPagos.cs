using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Services
{
    public class ServicioPagos
    {
        private readonly AppDbContext _context;

        public ServicioPagos(
            AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ValidarSaldoAsync(
            string clienteId,
            decimal monto)
        {
            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == clienteId);

            return cuenta != null &&
                   cuenta.Saldo >= monto;
        }

        public async Task<List<Pago>> ObtenerPagosAsync(
            string clienteId)
        {
            return await _context.Pagos
                .Include(p => p.Cobro)
                .Where(
                    p => p.ClienteId == clienteId)
                .OrderByDescending(
                    p => p.FechaPago)
                .ToListAsync();
        }
    }
}