using System.ComponentModel.DataAnnotations;

namespace ErpUnicah.Models;

public class Compra
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Número de compra")]
    public string NumeroCompra { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de factura del proveedor es obligatorio.")]
    [StringLength(60)]
    [Display(Name = "Factura del proveedor")]
    public string NumeroFacturaProveedor { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;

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

    [Display(Name = "Registrada por")]
    public int? EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de compra")]
    public DateTime FechaCompra { get; set; }

    [Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; }

    [Display(Name = "Fecha de recepción")]
    public DateTime? FechaRecepcion { get; set; }

    [Display(Name = "Estado")]
    public EstadoCompra Estado { get; set; } = EstadoCompra.Borrador;

    [Range(typeof(decimal), "0", "1000000000000")]
    public decimal Subtotal { get; set; }

    [Range(typeof(decimal), "0", "1000000000000")]
    public decimal Descuento { get; set; }

    [Range(typeof(decimal), "0", "1000000000000")]
    public decimal Impuesto { get; set; }

    [Range(typeof(decimal), "0", "1000000000000")]
    public decimal Total { get; set; }

    [StringLength(1000)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
}
