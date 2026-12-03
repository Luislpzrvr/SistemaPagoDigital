namespace SistemaPagoDigital.ViewModels
{
    public class DashboardViewModel
    {
        public decimal SaldoActual { get; set; }

        public decimal TotalRecargas { get; set; }

        public decimal TotalPagos { get; set; }

        public decimal IngresosTotales { get; set; }

        public int CobrosPendientes { get; set; }

        public int CobrosPagados { get; set; }

        public int CobrosValidados { get; set; }

        public List<DashboardMovimientoViewModel>
            Movimientos
        {
            get;
            set;
        } = new();

        public List<DashboardPagoViewModel>
            Pagos
        {
            get;
            set;
        } = new();
    }

    public class DashboardMovimientoViewModel
    {
        public DateTime Fecha { get; set; }

        public string Tipo
        {
            get;
            set;
        } = string.Empty;

        public decimal Monto { get; set; }

        public string Descripcion
        {
            get;
            set;
        } = string.Empty;
    }

    public class DashboardPagoViewModel
    {
        public DateTime Fecha { get; set; }

        public decimal Monto { get; set; }

        public string Descripcion
        {
            get;
            set;
        } = string.Empty;
    }
}