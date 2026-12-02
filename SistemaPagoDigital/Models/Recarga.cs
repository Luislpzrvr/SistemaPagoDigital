using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class Recarga
    {
        public int Id { get; set; }

        [Required]
        public int CuentaId { get; set; }

        public Cuenta Cuenta { get; set; }
            = null!;

        [Range(
            1,
            500000,
            ErrorMessage = "Monto inválido."
        )]
        public decimal Monto { get; set; }

        public DateTime Fecha { get; set; }
            = DateTime.Now;

        [StringLength(20)]
        public string Estado { get; set; }
            = "Aprobada";
    }
}