using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Cliente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [Display(Name = "Correo")]
    public string? Correo { get; set; }

    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La edad no puede ser negativa.")]
    [Display(Name = "Edad")]
    public int? Edad { get; set; }

    [Display(Name = "Sexo")]
    public string? Sexo { get; set; }

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;
}
