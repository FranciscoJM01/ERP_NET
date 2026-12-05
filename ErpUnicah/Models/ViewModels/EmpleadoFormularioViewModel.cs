using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ErpUnicah.Models.ViewModels;

public class EmpleadoFormularioViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La identidad es obligatoria.")]
    [StringLength(30)]
    [Display(Name = "Identidad")]
    public string Identidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [StringLength(254)]
    [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
    [Display(Name = "Correo")]
    public string? Correo { get; set; }

    [StringLength(30)]
    [Phone(ErrorMessage = "Ingrese un teléfono válido.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [StringLength(30)]
    [Display(Name = "Sexo")]
    public string? Sexo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de nacimiento")]
    public DateTime FechaNacimiento { get; set; }

    [Display(Name = "Estado")]
    public bool Activo { get; set; } = true;

    [Display(Name = "Fotografía")]
    public IFormFile? Fotografia { get; set; }

    public string? FotografiaActual { get; set; }
}
