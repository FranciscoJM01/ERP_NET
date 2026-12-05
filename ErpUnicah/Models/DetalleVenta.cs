using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class DetalleVenta
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta Venta { get; set; } = null!;

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    [Required]
    public string NombreProducto { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }
    public bool ProductoExento { get; set; }
    [StringLength(80)]
    public string? ImpuestoNombre { get; set; }
    public decimal TasaImpuesto { get; set; }
    public decimal Impuesto { get; set; }
}
