namespace SistemaPagoDigital.ViewModels
{
    public class RevisionPagoViewModel
    {
        public string NombreConductor { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        public string Confirmacion { get; set; } = string.Empty;
    }
}