using System.ComponentModel.DataAnnotations;

namespace SistemaPagoDigital.ViewModels;

public class CrearCobroViewModel
{
    [Required(ErrorMessage = "Ingresá el monto.")]
    [Range(typeof(decimal), "1", "500000", ErrorMessage = "Ingresá entre ₡1 y ₡500.000.")]
    public decimal? Monto { get; set; }

    [Required(ErrorMessage = "Ingresá la descripción.")]
    [StringLength(300, ErrorMessage = "Usá como máximo 300 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;
}
