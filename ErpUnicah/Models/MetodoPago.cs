using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class MetodoPago
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del método de pago es obligatorio.")]
    [StringLength(60)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
