using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Venta
{
    public int Id { get; set; }

    [Required]
    public string NumeroFactura { get; set; } = string.Empty;

    public DateTime Fecha { get; set; } = DateTime.Now;

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    [Range(1, int.MaxValue)]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; }
    public Moneda Moneda { get; set; } = null!;

    [Range(typeof(decimal), "0.000001", "1000000000")]
    [Display(Name = "Tipo de cambio")]
    public decimal TipoCambio { get; set; } = 1m;

    [Range(1, int.MaxValue)]
    [Display(Name = "Método de pago")]
    public int MetodoPagoId { get; set; }
    public MetodoPago MetodoPago { get; set; } = null!;

    [Range(1, int.MaxValue)]
    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;

    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}
