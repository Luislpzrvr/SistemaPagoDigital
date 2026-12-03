using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class Cobro
    {
        public int Id { get; set; }

        [Required]
        public string ConductorId { get; set; }
            = string.Empty;

        public ApplicationUser Conductor { get; set; }
            = null!;

        [Range(1, 500000)]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(300)]
        public string Descripcion { get; set; }
            = string.Empty;

        [Required]
        [StringLength(6)]
        public string CodigoVerificacion { get; set; }
            = string.Empty;

        public DateTime FechaCreacion { get; set; }
            = DateTime.Now;

        public DateTime FechaExpiracion { get; set; }

        public DateTime? FechaCancelacion { get; set; }

        [ConcurrencyCheck]
        [StringLength(20)]
        public string Estado { get; set; }
            = "Pendiente";
    }
}
