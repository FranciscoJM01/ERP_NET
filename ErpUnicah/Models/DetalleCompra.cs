using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class DetalleCompra
{
    public int Id { get; set; }

    public int CompraId { get; set; }
    public Compra Compra { get; set; } = null!;

    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string NombreProducto { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [Range(0, int.MaxValue)]
    public int CantidadRecibida { get; set; }

    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal CostoUnitario { get; set; }

    [Range(typeof(decimal), "0", "1000000000")]
    public decimal Descuento { get; set; }

    [StringLength(80)]
    public string NombreImpuesto { get; set; } = string.Empty;

    public decimal TasaImpuesto { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
}
