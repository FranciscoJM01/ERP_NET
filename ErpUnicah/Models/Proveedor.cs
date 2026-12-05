using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El RTN es obligatorio.")]
    [StringLength(20)]
    [Display(Name = "RTN")]
    public string RTN { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(100)]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = string.Empty;

    [StringLength(300)]
    [Url(ErrorMessage = "Ingrese una URL válida.")]
    [Display(Name = "Sitio web")]
    public string? SitioWeb { get; set; }

    [StringLength(254)]
    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [Display(Name = "Correo electrónico")]
    public string? CorreoElectronico { get; set; }

    [StringLength(30)]
    [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(500)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [Display(Name = "Estado")]
    public bool Activo { get; set; } = true;
}
