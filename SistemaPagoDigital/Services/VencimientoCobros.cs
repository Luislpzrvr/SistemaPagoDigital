using System.Data.Common;

namespace SistemaPagoDigital.Services;

public class VencimientoCobros : BackgroundService
{
    private readonly IServiceScopeFactory _ambitos;
    private readonly ILogger<VencimientoCobros> _logger;

    public VencimientoCobros(IServiceScopeFactory ambitos, ILogger<VencimientoCobros> logger)
    {
        _ambitos = ambitos;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken cancelacion)
    {
        using var reloj = new PeriodicTimer(TimeSpan.FromSeconds(15));
        do
        {
            try
            {
                await using var ambito = _ambitos.CreateAsyncScope();
                var servicio = ambito.ServiceProvider.GetRequiredService<ServicioCobros>();
                await servicio.ExpirarAsync(null, cancelacion);
            }
            catch (Exception error) when (error is DbException || error is TimeoutException)
            {
                _logger.LogError(error, "Falló la actualización de cobros vencidos.");
            }
        }
        while (await reloj.WaitForNextTickAsync(cancelacion));
    }
}
