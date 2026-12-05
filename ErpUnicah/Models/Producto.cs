using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Producto : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código es obligatorio.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public bool Exento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un impuesto.")]
    [Display(Name = "Impuesto")]
    public int ImpuestoId { get; set; } = 1;

    public Impuesto? Impuesto { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La existencia no puede ser negativa.")]
    public int Existencia { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La existencia mínima no puede ser negativa.")]
    public int ExistenciaMinima { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Precio <= 0)
        {
            yield return new ValidationResult(
                "El precio debe ser mayor que 0.",
                new[] { nameof(Precio) });
        }
    }
}
