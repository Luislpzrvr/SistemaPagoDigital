using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(150)]
        public string NombreCompleto { get; set; }
            = string.Empty;

        public DateTime FechaRegistro { get; set; }
            = DateTime.Now;

        public Cuenta? Cuenta { get; set; }
    }
}