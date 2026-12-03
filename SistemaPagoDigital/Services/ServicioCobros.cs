using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Services;

public class ServicioCobros
{
    private readonly AppDbContext _context;

    public ServicioCobros(AppDbContext context)
    {
        _context = context;
    }

    public Task<int> ExpirarAsync(string? conductorId, CancellationToken cancelacion)
    {
        var ahora = DateTime.Now;
        var vencidos = _context.Cobros.Where(c =>
            c.Estado == "Pendiente" && c.FechaExpiracion <= ahora);

        if (conductorId != null)
        {
            vencidos = vencidos.Where(c => c.ConductorId == conductorId);
        }

        return vencidos.ExecuteUpdateAsync(
            cambios => cambios.SetProperty(c => c.Estado, "Expirado"), cancelacion);
    }

    public async Task<bool> CancelarAsync(int id, string conductorId)
    {
        var ahora = DateTime.Now;

        // La condición y el cambio se ejecutan juntos. Si el cliente ya pagó,
        // la fila deja de cumplir la condición y la cancelación se rechaza.
        var filas = await _context.Cobros
            .Where(c => c.Id == id && c.ConductorId == conductorId
                && c.Estado == "Pendiente" && c.FechaExpiracion > ahora)
            .ExecuteUpdateAsync(cambios => cambios
                .SetProperty(c => c.Estado, "Cancelado")
                .SetProperty(c => c.FechaCancelacion, ahora));

        return filas == 1;
    }

    public async Task<bool> CrearAsync(string conductorId, decimal monto, string descripcion)
    {
        var ahora = DateTime.Now;
        var cobro = new Cobro
        {
            ConductorId = conductorId,
            Monto = monto,
            Descripcion = descripcion,
            FechaCreacion = ahora,
            FechaExpiracion = ahora.AddMinutes(5),
            Estado = "Pendiente"
        };

        _context.Cobros.Add(cobro);

        for (var intento = 0; intento < 5; intento++)
        {
            cobro.CodigoVerificacion = RandomNumberGenerator
                .GetInt32(100000, 1000000).ToString();

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException error) when (
                error.InnerException is SqlException sql &&
                (sql.Number == 2601 || sql.Number == 2627) &&
                sql.Message.Contains("UX_Cobros_CodigoPendiente", StringComparison.Ordinal))
            {
                // SQL Server rechazó el código repetido. La misma entidad
                // sigue pendiente de inserción y se reintenta con otro código.
            }
        }

        _context.Entry(cobro).State = EntityState.Detached;
        return false;
    }
}
