using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Moneda
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código de moneda es obligatorio.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Use el código ISO de tres letras.")]
    [Display(Name = "Código ISO")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de la moneda es obligatorio.")]
    [StringLength(80)]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El símbolo es obligatorio.")]
    [StringLength(8)]
    [Display(Name = "Símbolo")]
    public string Simbolo { get; set; } = string.Empty;

    [Display(Name = "Activa")]
    public bool Activa { get; set; } = true;

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
