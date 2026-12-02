using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class Movimiento
    {
        public int Id { get; set; }

        [Required]
        public int CuentaId { get; set; }

        public Cuenta Cuenta { get; set; }
            = null!;

        [Required]
        public TipoMovimiento Tipo { get; set; }

        [Range(0, 999999999)]
        public decimal Monto { get; set; }

        [Range(0, 999999999)]
        public decimal SaldoResultante
        {
            get;
            set;
        }

        public DateTime Fecha { get; set; }
            = DateTime.Now;

        [StringLength(300)]
        public string Descripcion { get; set; }
            = string.Empty;
    }
}