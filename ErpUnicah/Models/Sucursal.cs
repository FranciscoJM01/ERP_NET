using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Sucursal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código de sucursal es obligatorio.")]
    [StringLength(20)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de sucursal es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
    [StringLength(120)]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
