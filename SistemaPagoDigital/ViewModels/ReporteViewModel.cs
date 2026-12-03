namespace SistemaPagoDigital.ViewModels
{
    public class ReporteViewModel
    {
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public int Pendientes { get; set; }

        public int Pagados { get; set; }

        public int Validados { get; set; }

        public int Expirados { get; set; }

        public int Cancelados { get; set; }

        public decimal IngresosHoy { get; set; }

        public decimal IngresosSemana { get; set; }

        public decimal IngresosMes { get; set; }

        public decimal IngresosTotales { get; set; }

        public List<PagoDetalleViewModel> Pagos
        {
            get;
            set;
        } = new();
    }

    public class PagoDetalleViewModel
    {
        public int PagoId { get; set; }

        public int CobroId { get; set; }

        public decimal Monto { get; set; }

        public string ClienteEmail
        {
            get;
            set;
        } = string.Empty;

        public DateTime FechaPago
        {
            get;
            set;
        }

        public bool Validado
        {
            get;
            set;
        }
    }
}