using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Impuesto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del impuesto es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "100", ErrorMessage = "La tasa debe estar entre 0% y 100%.")]
    [Display(Name = "Tasa (%)")]
    public decimal TasaPorcentaje { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
