using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class Cuenta
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; }
            = string.Empty;

        public ApplicationUser Usuario { get; set; }
            = null!;

        [Range(0, 999999999)]
        public decimal Saldo { get; set; }

        public DateTime FechaUltimaActualizacion
        {
            get;
            set;
        } = DateTime.Now;

        public ICollection<Pago> Pagos { get; set; }
            = new List<Pago>();

        public ICollection<Movimiento> Movimientos { get; set; }
            = new List<Movimiento>();
    }
}