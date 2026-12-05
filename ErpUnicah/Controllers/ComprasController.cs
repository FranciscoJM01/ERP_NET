using System.Text.Json;
using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ComprasController : Controller
{
    private readonly ErpContext _context;

    public ComprasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(EstadoCompra? estado = null)
    {
        var todas = await _context.Compras
            .AsNoTracking()
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Empleado)
            .Include(compra => compra.Moneda)
            .Include(compra => compra.MetodoPago)
            .Include(compra => compra.Sucursal)
            .OrderByDescending(compra => compra.FechaRegistro)
            .ToListAsync();

        ViewBag.EstadoFiltro = estado;
        ViewBag.TotalCompras = todas.Count;
        ViewBag.BorradorCount = todas.Count(compra => compra.Estado == EstadoCompra.Borrador);
        ViewBag.RecibidaCount = todas.Count(compra => compra.Estado == EstadoCompra.Recibida);
        ViewBag.CanceladaCount = todas.Count(compra => compra.Estado == EstadoCompra.Cancelada);

        var filtradas = estado.HasValue
            ? todas.Where(compra => compra.Estado == estado.Value).ToList()
            : todas;

        return View(filtradas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compra = await ObtenerCompraAsync(id.Value);
        return compra == null ? NotFound() : View(compra);
    }

    public async Task<IActionResult> Create()
    {
        var formulario = new CrearCompraViewModel();
        await CargarOpcionesAsync(formulario);
        return View(formulario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearCompraViewModel formulario)
    {
        formulario.Detalles ??= [];
        formulario.NumeroFacturaProveedor = formulario.NumeroFacturaProveedor?.Trim() ?? string.Empty;
        await ValidarEncabezadoAsync(formulario);
        await ValidarCatalogosAsync(formulario);
        if (!ModelState.IsValid)
        {
            await CargarOpcionesAsync(formulario);
            return View(formulario);
        }

        var detalles = await CrearDetallesAsync(formulario);
        if (!ModelState.IsValid || detalles == null)
        {
            await CargarOpcionesAsync(formulario);
            return View(formulario);
        }

        var compra = new Compra
        {
            NumeroCompra = $"TMP-{Guid.NewGuid():N}"[..30],
            NumeroFacturaProveedor = formulario.NumeroFacturaProveedor.Trim(),
            ProveedorId = formulario.ProveedorId,
            EmpleadoId = formulario.EmpleadoId,
            MonedaId = formulario.MonedaId,
            TipoCambio = formulario.TipoCambio,
            MetodoPagoId = formulario.MetodoPagoId,
            SucursalId = formulario.SucursalId,
            FechaCompra = formulario.FechaCompra,
            FechaRegistro = DateTime.Now,
            Estado = EstadoCompra.Borrador,
            Observaciones = formulario.Observaciones?.Trim(),
            Detalles = detalles
        };
        CalcularTotales(compra);

        await using var transaccion = await _context.Database.BeginTransactionAsync();
        _context.Compras.Add(compra);
        await _context.SaveChangesAsync();

        compra.NumeroCompra = $"CMP-{compra.FechaCompra:yyyy}-{compra.Id:D6}";
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        return RedirectToAction(nameof(Details), new { id = compra.Id });
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compra = await _context.Compras
            .AsNoTracking()
            .Include(item => item.Detalles)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            return BadRequest("Solo se pueden editar compras en borrador.");
        }

        var formulario = CrearFormulario(compra);
        await CargarOpcionesAsync(formulario, compra.ProveedorId, compra.EmpleadoId,
            compra.MonedaId, compra.MetodoPagoId, compra.SucursalId);
        return View(formulario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CrearCompraViewModel formulario)
    {
        formulario.Detalles ??= [];
        formulario.NumeroFacturaProveedor = formulario.NumeroFacturaProveedor?.Trim() ?? string.Empty;
        if (id != formulario.Id)
        {
            return NotFound();
        }

        var compra = await _context.Compras
            .Include(item => item.Detalles)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            return BadRequest("Solo se pueden editar compras en borrador.");
        }

        await ValidarEncabezadoAsync(formulario, compra.Id, compra.ProveedorId, compra.EmpleadoId);
        await ValidarCatalogosAsync(formulario, compra.MonedaId, compra.MetodoPagoId, compra.SucursalId);
        if (!ModelState.IsValid)
        {
            await CargarOpcionesAsync(formulario, compra.ProveedorId, compra.EmpleadoId,
                compra.MonedaId, compra.MetodoPagoId, compra.SucursalId);
            return View(formulario);
        }

        var detalles = await CrearDetallesAsync(formulario);
        if (!ModelState.IsValid || detalles == null)
        {
            await CargarOpcionesAsync(formulario, compra.ProveedorId, compra.EmpleadoId,
                compra.MonedaId, compra.MetodoPagoId, compra.SucursalId);
            return View(formulario);
        }

        compra.NumeroFacturaProveedor = formulario.NumeroFacturaProveedor.Trim();
        compra.ProveedorId = formulario.ProveedorId;
        compra.EmpleadoId = formulario.EmpleadoId;
        compra.MonedaId = formulario.MonedaId;
        compra.TipoCambio = formulario.TipoCambio;
        compra.MetodoPagoId = formulario.MetodoPagoId;
        compra.SucursalId = formulario.SucursalId;
        compra.FechaCompra = formulario.FechaCompra;
        compra.Observaciones = formulario.Observaciones?.Trim();
        _context.DetallesCompra.RemoveRange(compra.Detalles);
        compra.Detalles = detalles;
        CalcularTotales(compra);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = compra.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recibir(int id)
    {
        var compra = await _context.Compras
            .Include(item => item.Detalles)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            TempData["Error"] = "Solo se pueden recibir compras que estén en borrador.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var cantidades = compra.Detalles
            .GroupBy(detalle => detalle.ProductoId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Sum(detalle => (long)detalle.Cantidad));

        if (cantidades.Any(item => item.Value > int.MaxValue))
        {
            TempData["Error"] = "La cantidad acumulada de un producto excede el límite permitido.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await using var transaccion = await _context.Database.BeginTransactionAsync();
        foreach (var (productoId, cantidadLarga) in cantidades)
        {
            var cantidad = (int)cantidadLarga;
            var filasActualizadas = await _context.Productos
                .Where(producto => producto.Id == productoId &&
                                   producto.Existencia <= int.MaxValue - cantidad)
                .ExecuteUpdateAsync(actualizacion => actualizacion
                    .SetProperty(producto => producto.Existencia, producto => producto.Existencia + cantidad));

            if (filasActualizadas != 1)
            {
                await transaccion.RollbackAsync();
                TempData["Error"] = "No se pudo actualizar una existencia. No se recibió la compra.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        foreach (var detalle in compra.Detalles)
        {
            detalle.CantidadRecibida = detalle.Cantidad;
        }

        compra.Estado = EstadoCompra.Recibida;
        compra.FechaRecepcion = DateTime.Now;
        await _context.SaveChangesAsync();
        await transaccion.CommitAsync();

        TempData["Mensaje"] = $"Compra {compra.NumeroCompra} recibida. El inventario fue actualizado.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(int id)
    {
        var compra = await _context.Compras.FindAsync(id);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            TempData["Error"] = "Solo se pueden cancelar compras que estén en borrador.";
            return RedirectToAction(nameof(Details), new { id });
        }

        compra.Estado = EstadoCompra.Cancelada;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Compra {compra.NumeroCompra} cancelada.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var compra = await ObtenerCompraAsync(id.Value);
        if (compra == null)
        {
            return NotFound();
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            return BadRequest("Solo se pueden eliminar compras en borrador.");
        }

        return View(compra);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var compra = await _context.Compras.FindAsync(id);
        if (compra == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (compra.Estado != EstadoCompra.Borrador)
        {
            return BadRequest("Solo se pueden eliminar compras en borrador.");
        }

        _context.Compras.Remove(compra);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task<Compra?> ObtenerCompraAsync(int id)
    {
        return await _context.Compras
            .AsNoTracking()
            .Include(compra => compra.Proveedor)
            .Include(compra => compra.Empleado)
            .Include(compra => compra.Moneda)
            .Include(compra => compra.MetodoPago)
            .Include(compra => compra.Sucursal)
            .Include(compra => compra.Detalles)
            .SingleOrDefaultAsync(compra => compra.Id == id);
    }

    private async Task ValidarEncabezadoAsync(
        CrearCompraViewModel formulario,
        int? compraId = null,
        int? proveedorActualId = null,
        int? empleadoActualId = null)
    {
        var proveedor = await _context.Proveedores
            .SingleOrDefaultAsync(item => item.Id == formulario.ProveedorId);
        if (proveedor == null || (!proveedor.Activo && proveedor.Id != proveedorActualId))
        {
            ModelState.AddModelError(nameof(formulario.ProveedorId), "Seleccione un proveedor activo.");
        }

        if (formulario.EmpleadoId.HasValue)
        {
            var empleado = await _context.Empleados
                .SingleOrDefaultAsync(item => item.Id == formulario.EmpleadoId.Value);
            if (empleado == null || (!empleado.Activo && empleado.Id != empleadoActualId))
            {
                ModelState.AddModelError(nameof(formulario.EmpleadoId), "Seleccione un empleado activo.");
            }
        }

        if (await _context.Compras.AnyAsync(compra =>
                compra.ProveedorId == formulario.ProveedorId &&
                compra.NumeroFacturaProveedor == formulario.NumeroFacturaProveedor &&
                (!compraId.HasValue || compra.Id != compraId.Value)))
        {
            ModelState.AddModelError(nameof(formulario.NumeroFacturaProveedor),
                "Ya existe una compra con esa factura para el proveedor seleccionado.");
        }
    }

    private async Task ValidarCatalogosAsync(
        CrearCompraViewModel formulario,
        int? monedaActualId = null,
        int? metodoActualId = null,
        int? sucursalActualId = null)
    {
        var moneda = await _context.Monedas
            .SingleOrDefaultAsync(item => item.Id == formulario.MonedaId);
        if (moneda == null || (!moneda.Activa && moneda.Id != monedaActualId))
        {
            ModelState.AddModelError(nameof(formulario.MonedaId), "Seleccione una moneda activa.");
        }
        else if (moneda.Codigo == "HNL")
        {
            formulario.TipoCambio = 1m;
            ModelState.Remove(nameof(formulario.TipoCambio));
        }

        if (!await _context.MetodosPago.AnyAsync(item =>
                item.Id == formulario.MetodoPagoId &&
                (item.Activo || item.Id == metodoActualId)))
        {
            ModelState.AddModelError(nameof(formulario.MetodoPagoId), "Seleccione un método de pago activo.");
        }

        if (!await _context.Sucursales.AnyAsync(item =>
                item.Id == formulario.SucursalId &&
                (item.Activa || item.Id == sucursalActualId)))
        {
            ModelState.AddModelError(nameof(formulario.SucursalId), "Seleccione una sucursal activa.");
        }
    }

    private async Task<List<DetalleCompra>?> CrearDetallesAsync(CrearCompraViewModel formulario)
    {
        if (formulario.Detalles.Count == 0)
        {
            ModelState.AddModelError(nameof(formulario.Detalles), "Agregue al menos un producto.");
            return null;
        }

        var ids = formulario.Detalles
            .Select(detalle => detalle.ProductoId)
            .Where(id => id > 0)
            .Distinct()
            .ToArray();

        var productos = await _context.Productos
            .Include(producto => producto.Impuesto)
            .Where(producto => ids.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);

        var detalles = new List<DetalleCompra>(formulario.Detalles.Count);
        for (var index = 0; index < formulario.Detalles.Count; index++)
        {
            var linea = formulario.Detalles[index];
            if (!productos.TryGetValue(linea.ProductoId, out var producto))
            {
                ModelState.AddModelError($"Detalles[{index}].ProductoId", "Seleccione un producto válido.");
                continue;
            }

            if (producto.Impuesto == null)
            {
                ModelState.AddModelError($"Detalles[{index}].ProductoId",
                    "El producto seleccionado no tiene un impuesto configurado.");
                continue;
            }

            var importeBruto = decimal.Round(
                linea.CostoUnitario * linea.Cantidad,
                2,
                MidpointRounding.AwayFromZero);
            if (linea.Descuento > importeBruto)
            {
                ModelState.AddModelError($"Detalles[{index}].Descuento",
                    "El descuento no puede ser mayor que el importe de la línea.");
                continue;
            }

            var subtotal = decimal.Round(importeBruto - linea.Descuento, 2, MidpointRounding.AwayFromZero);
            var tasaImpuesto = producto.Impuesto.TasaPorcentaje / 100m;
            var impuesto = decimal.Round(subtotal * tasaImpuesto, 2, MidpointRounding.AwayFromZero);

            detalles.Add(new DetalleCompra
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                Cantidad = linea.Cantidad,
                CantidadRecibida = 0,
                CostoUnitario = linea.CostoUnitario,
                Descuento = linea.Descuento,
                NombreImpuesto = producto.Impuesto.Nombre,
                TasaImpuesto = tasaImpuesto,
                Subtotal = subtotal,
                Impuesto = impuesto,
                Total = subtotal + impuesto
            });
        }

        return detalles;
    }

    private static void CalcularTotales(Compra compra)
    {
        compra.Subtotal = compra.Detalles.Sum(detalle =>
            decimal.Round(detalle.CostoUnitario * detalle.Cantidad, 2, MidpointRounding.AwayFromZero));
        compra.Descuento = compra.Detalles.Sum(detalle => detalle.Descuento);
        compra.Impuesto = compra.Detalles.Sum(detalle => detalle.Impuesto);
        compra.Total = compra.Subtotal - compra.Descuento + compra.Impuesto;
    }

    private async Task CargarOpcionesAsync(
        CrearCompraViewModel formulario,
        int? proveedorSeleccionado = null,
        int? empleadoSeleccionado = null,
        int? monedaSeleccionada = null,
        int? metodoSeleccionado = null,
        int? sucursalSeleccionada = null)
    {
        var proveedores = await _context.Proveedores
            .AsNoTracking()
            .Where(proveedor => proveedor.Activo || proveedor.Id == proveedorSeleccionado)
            .OrderBy(proveedor => proveedor.Nombre)
            .ToListAsync();
        formulario.Proveedores = proveedores.Select(proveedor =>
            new SelectListItem(proveedor.Nombre, proveedor.Id.ToString(), proveedor.Id == proveedorSeleccionado));

        var empleados = await _context.Empleados
            .AsNoTracking()
            .Where(empleado => empleado.Activo || empleado.Id == empleadoSeleccionado)
            .OrderBy(empleado => empleado.Nombre)
            .ToListAsync();
        formulario.Empleados = empleados.Select(empleado =>
            new SelectListItem(empleado.Nombre, empleado.Id.ToString(), empleado.Id == empleadoSeleccionado));

        var monedas = await _context.Monedas
            .AsNoTracking()
            .Where(moneda => moneda.Activa || moneda.Id == monedaSeleccionada)
            .OrderBy(moneda => moneda.Codigo)
            .ToListAsync();
        formulario.Monedas = monedas.Select(moneda => new SelectListItem(
            $"{moneda.Codigo} - {moneda.Nombre} ({moneda.Simbolo})",
            moneda.Id.ToString(),
            moneda.Id == monedaSeleccionada));

        var metodos = await _context.MetodosPago
            .AsNoTracking()
            .Where(metodo => metodo.Activo || metodo.Id == metodoSeleccionado)
            .OrderBy(metodo => metodo.Nombre)
            .ToListAsync();
        formulario.MetodosPago = metodos.Select(metodo => new SelectListItem(
            metodo.Nombre, metodo.Id.ToString(), metodo.Id == metodoSeleccionado));

        var sucursales = await _context.Sucursales
            .AsNoTracking()
            .Where(sucursal => sucursal.Activa || sucursal.Id == sucursalSeleccionada)
            .OrderBy(sucursal => sucursal.Nombre)
            .ToListAsync();
        formulario.Sucursales = sucursales.Select(sucursal => new SelectListItem(
            sucursal.Nombre, sucursal.Id.ToString(), sucursal.Id == sucursalSeleccionada));

        var productos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Impuesto)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();
        formulario.Productos = productos.Select(producto => new SelectListItem(
            $"{producto.Nombre} — {producto.Impuesto?.Nombre ?? "Sin impuesto"} {producto.Impuesto?.TasaPorcentaje.ToString("0.##") ?? "0"}%",
            producto.Id.ToString()));

        ViewBag.ProductosMetadataJson = JsonSerializer.Serialize(productos.Select(producto => new
        {
            id = producto.Id,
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

    private static CrearCompraViewModel CrearFormulario(Compra compra)
    {
        return new CrearCompraViewModel
        {
            Id = compra.Id,
            NumeroFacturaProveedor = compra.NumeroFacturaProveedor,
            ProveedorId = compra.ProveedorId,
            EmpleadoId = compra.EmpleadoId,
            MonedaId = compra.MonedaId,
            TipoCambio = compra.TipoCambio,
            MetodoPagoId = compra.MetodoPagoId,
            SucursalId = compra.SucursalId,
            FechaCompra = compra.FechaCompra,
            Observaciones = compra.Observaciones,
            Detalles = compra.Detalles.Select(detalle => new LineaCompraViewModel
            {
                ProductoId = detalle.ProductoId,
                Cantidad = detalle.Cantidad,
                CostoUnitario = detalle.CostoUnitario,
                Descuento = detalle.Descuento
            }).ToList()
        };
    }
}
