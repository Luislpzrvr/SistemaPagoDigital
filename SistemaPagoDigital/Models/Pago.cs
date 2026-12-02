using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        public int CobroId { get; set; }

        public Cobro Cobro { get; set; }
            = null!;

        [Required]
        public string ClienteId { get; set; }
            = string.Empty;

        public ApplicationUser Cliente { get; set; }
            = null!;

        [Range(1, 500000)]
        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }
            = DateTime.Now;

        public bool ValidadoPorConductor
        {
            get;
            set;
        } = false;

        public DateTime? FechaValidacion
        {
            get;
            set;
        }
    }
}