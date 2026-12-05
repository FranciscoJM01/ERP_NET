using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ErpUnicah.Models.ViewModels;

public class CrearCompraViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ingrese el número de factura del proveedor.")]
    [StringLength(60)]
    [Display(Name = "Factura del proveedor")]
    public string NumeroFacturaProveedor { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor.")]
    [Display(Name = "Proveedor")]
    public int ProveedorId { get; set; }

    [Display(Name = "Registrada por")]
    public int? EmpleadoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una moneda.")]
    [Display(Name = "Moneda")]
    public int MonedaId { get; set; } = 1;

    [Range(typeof(decimal), "0.000001", "1000000000", ErrorMessage = "El tipo de cambio debe ser mayor que cero.")]
    [Display(Name = "Tipo de cambio (HNL por unidad)")]
    public decimal TipoCambio { get; set; } = 1m;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un método de pago.")]
    [Display(Name = "Método de pago")]
    public int MetodoPagoId { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una sucursal.")]
    [Display(Name = "Sucursal")]
    public int SucursalId { get; set; } = 1;

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de compra")]
    public DateTime FechaCompra { get; set; } = DateTime.Today;

    [StringLength(1000)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    [MinLength(1, ErrorMessage = "Agregue al menos un producto.")]
    public List<LineaCompraViewModel> Detalles { get; set; } = [new()];

    [BindNever]
    public IEnumerable<SelectListItem> Proveedores { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Empleados { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Productos { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Monedas { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> MetodosPago { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Sucursales { get; set; } = [];
}

public class LineaCompraViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;

    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Ingrese un costo unitario válido.")]
    [Display(Name = "Costo unitario")]
    public decimal CostoUnitario { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "El descuento no puede ser negativo.")]
    [Display(Name = "Descuento")]
    public decimal Descuento { get; set; }
}
