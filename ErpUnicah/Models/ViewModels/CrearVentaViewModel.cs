using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ErpUnicah.Models.ViewModels;

public class CrearVentaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    [Display(Name = "Cliente")]
    public int ClienteId { get; set; }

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

    [MinLength(1, ErrorMessage = "Agregue al menos un producto.")]
    public List<LineaVentaViewModel> Detalles { get; set; } = [new()];

    [BindNever]
    public IEnumerable<SelectListItem> Clientes { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Productos { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Monedas { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> MetodosPago { get; set; } = [];

    [BindNever]
    public IEnumerable<SelectListItem> Sucursales { get; set; } = [];
}

public class LineaVentaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;
}
