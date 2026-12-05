using System.Globalization;
using System.Text.Json;
using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using ErpUnicah.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

namespace ErpUnicah.Controllers;

public class VentasController : Controller
{
    private readonly ErpContext _context;

    public VentasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Moneda)
            .Include(venta => venta.MetodoPago)
            .Include(venta => venta.Sucursal)
            .OrderByDescending(venta => venta.Fecha)
            .ToListAsync();

        return View(ventas);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new CrearVentaViewModel();
        await CargarOpcionesAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearVentaViewModel viewModel)
    {
        viewModel.Detalles ??= [];
        if (viewModel.Detalles.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.Detalles), "Agregue al menos un producto.");
        }

        await ValidarCatalogosAsync(viewModel);
        if (!ModelState.IsValid)
        {
            return await VolverAlFormularioAsync(viewModel);
        }

        var cliente = await _context.Clientes
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == viewModel.ClienteId && item.Activo);
        if (cliente == null)
        {
            ModelState.AddModelError(nameof(viewModel.ClienteId), "El cliente seleccionado no existe o está inactivo.");
            return await VolverAlFormularioAsync(viewModel);
        }

        var cantidades = viewModel.Detalles
            .GroupBy(detalle => detalle.ProductoId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(detalle => (long)detalle.Cantidad));

        if (cantidades.Any(item => item.Value > int.MaxValue))
        {
            ModelState.AddModelError(nameof(viewModel.Detalles), "La cantidad total de un producto es demasiado alta.");
            return await VolverAlFormularioAsync(viewModel);
        }

        var productos = await _context.Productos
            .Include(producto => producto.Impuesto)
            .Where(producto => cantidades.Keys.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);

        foreach (var (productoId, cantidad) in cantidades)
        {
            if (!productos.TryGetValue(productoId, out var producto))
            {
                ModelState.AddModelError(nameof(viewModel.Detalles), "Uno de los productos seleccionados ya no existe.");
                continue;
            }

            if (producto.Existencia < cantidad)
            {
                ModelState.AddModelError(nameof(viewModel.Detalles),
                    $"Existencia insuficiente para {producto.Nombre}. Disponible: {producto.Existencia}.");
            }
        }

        if (!ModelState.IsValid)
        {
            return await VolverAlFormularioAsync(viewModel);
        }

        await using var transaccion = await _context.Database.BeginTransactionAsync();

        foreach (var (productoId, cantidadLarga) in cantidades)
        {
            var cantidad = (int)cantidadLarga;
            var filasActualizadas = await _context.Productos
                .Where(producto => producto.Id == productoId && producto.Existencia >= cantidad)
                .ExecuteUpdateAsync(actualizacion => actualizacion
                    .SetProperty(producto => producto.Existencia, producto => producto.Existencia - cantidad));

            if (filasActualizadas != 1)
            {
                await transaccion.RollbackAsync();
                var nombre = productos[productoId].Nombre;
                ModelState.AddModelError(nameof(viewModel.Detalles),
                    $"La existencia de {nombre} cambió y ya no es suficiente para completar la venta.");
                return await VolverAlFormularioAsync(viewModel);
            }
        }

        var venta = new Venta
        {
            NumeroFactura = $"PENDIENTE-{Guid.NewGuid():N}",
            Fecha = DateTime.Now,
            ClienteId = cliente.Id,
            MonedaId = viewModel.MonedaId,
            TipoCambio = viewModel.TipoCambio,
            MetodoPagoId = viewModel.MetodoPagoId,
            SucursalId = viewModel.SucursalId
        };

        foreach (var (productoId, cantidadLarga) in cantidades)
        {
            var producto = productos[productoId];
            var cantidad = (int)cantidadLarga;
            var precioUnitario = decimal.Round(
                producto.Precio / viewModel.TipoCambio,
                2,
                MidpointRounding.AwayFromZero);
            var subtotalLinea = precioUnitario * cantidad;
            var tasaImpuesto = producto.Impuesto!.TasaPorcentaje / 100m;
            var impuestoLinea = decimal.Round(subtotalLinea * tasaImpuesto, 2, MidpointRounding.AwayFromZero);

            venta.Detalles.Add(new DetalleVenta
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = precioUnitario,
                ProductoExento = tasaImpuesto == 0,
                ImpuestoNombre = producto.Impuesto.Nombre,
                TasaImpuesto = tasaImpuesto,
                Impuesto = impuestoLinea
            });

            venta.Subtotal += subtotalLinea;
            venta.Impuesto += impuestoLinea;
        }

        venta.Total = venta.Subtotal + venta.Impuesto;
        _context.Ventas.Add(venta);
        await _context.SaveChangesAsync();

        venta.NumeroFactura = $"FAC-{venta.Fecha:yyyy}-{venta.Id:D6}";
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        TempData["Mensaje"] = $"Venta {venta.NumeroFactura} registrada correctamente.";
        return RedirectToAction(nameof(Details), new { id = venta.Id });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await ObtenerVentaAsync(id.Value);
        return venta == null ? NotFound() : View(venta);
    }

    public async Task<IActionResult> FacturaPdf(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await ObtenerVentaAsync(id.Value);
        if (venta == null)
        {
            return NotFound();
        }

        var pdf = new FacturaPdfDocument(venta).GeneratePdf();
        return File(pdf, "application/pdf", $"Factura-{venta.NumeroFactura}.pdf");
    }

    private Task<Venta?> ObtenerVentaAsync(int id)
    {
        return _context.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Moneda)
            .Include(venta => venta.MetodoPago)
            .Include(venta => venta.Sucursal)
            .Include(venta => venta.Detalles)
            .SingleOrDefaultAsync(venta => venta.Id == id);
    }

    private async Task<IActionResult> VolverAlFormularioAsync(CrearVentaViewModel viewModel)
    {
        await CargarOpcionesAsync(viewModel);
        return View("Create", viewModel);
    }

    private async Task ValidarCatalogosAsync(CrearVentaViewModel viewModel)
    {
        var moneda = await _context.Monedas
            .SingleOrDefaultAsync(item => item.Id == viewModel.MonedaId);
        if (moneda == null || !moneda.Activa)
        {
            ModelState.AddModelError(nameof(viewModel.MonedaId), "Seleccione una moneda activa.");
        }
        else if (moneda.Codigo == "HNL")
        {
            viewModel.TipoCambio = 1m;
            ModelState.Remove(nameof(viewModel.TipoCambio));
        }

        if (!await _context.MetodosPago.AnyAsync(item =>
                item.Id == viewModel.MetodoPagoId && item.Activo))
        {
            ModelState.AddModelError(nameof(viewModel.MetodoPagoId), "Seleccione un método de pago activo.");
        }

        if (!await _context.Sucursales.AnyAsync(item =>
                item.Id == viewModel.SucursalId && item.Activa))
        {
            ModelState.AddModelError(nameof(viewModel.SucursalId), "Seleccione una sucursal activa.");
        }
    }

    private async Task CargarOpcionesAsync(CrearVentaViewModel viewModel)
    {
        viewModel.Clientes = await _context.Clientes
            .AsNoTracking()
            .Where(cliente => cliente.Activo)
            .OrderBy(cliente => cliente.Nombre)
            .Select(cliente => new SelectListItem(cliente.Nombre, cliente.Id.ToString()))
            .ToListAsync();

        var monedas = await _context.Monedas
            .AsNoTracking()
            .Where(moneda => moneda.Activa)
            .OrderBy(moneda => moneda.Codigo)
            .ToListAsync();

        viewModel.Monedas = monedas
            .Select(moneda => new SelectListItem(
                $"{moneda.Codigo} - {moneda.Nombre} ({moneda.Simbolo})",
                moneda.Id.ToString(),
                moneda.Id == viewModel.MonedaId))
            .ToList();

        viewModel.MetodosPago = await _context.MetodosPago
            .AsNoTracking()
            .Where(metodo => metodo.Activo)
            .OrderBy(metodo => metodo.Nombre)
            .Select(metodo => new SelectListItem(
                metodo.Nombre, metodo.Id.ToString(), metodo.Id == viewModel.MetodoPagoId))
            .ToListAsync();

        viewModel.Sucursales = await _context.Sucursales
            .AsNoTracking()
            .Where(sucursal => sucursal.Activa)
            .OrderBy(sucursal => sucursal.Nombre)
            .Select(sucursal => new SelectListItem(
                sucursal.Nombre, sucursal.Id.ToString(), sucursal.Id == viewModel.SucursalId))
            .ToListAsync();

        var cultura = CultureInfo.GetCultureInfo("es-HN");
        var productos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Impuesto)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();

        viewModel.Productos = productos.Select(producto => new SelectListItem(
                $"{producto.Nombre} - L {producto.Precio.ToString("N2", cultura)} ({producto.Impuesto!.Nombre} {producto.Impuesto.TasaPorcentaje:0.##}%; disp. {producto.Existencia})",
                producto.Id.ToString()));

        ViewBag.ProductosMetadataJson = JsonSerializer.Serialize(productos.Select(producto => new
        {
            id = producto.Id,
            nombre = producto.Nombre,
            precio = producto.Precio,
            existencia = producto.Existencia,
            tasa = producto.Impuesto?.TasaPorcentaje ?? 0m,
            impuesto = producto.Impuesto?.Nombre ?? "Exento"
        }));

        ViewBag.MonedasMetadataJson = JsonSerializer.Serialize(monedas.Select(moneda => new
        {
            id = moneda.Id,
            codigo = moneda.Codigo,
            simbolo = moneda.Simbolo
        }));
    }
}
