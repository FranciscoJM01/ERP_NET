using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ProductosController : Controller
{
    private readonly ErpContext _context;

    public ProductosController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? estado = null)
    {
        var todos = await _context.Productos
            .AsNoTracking()
            .Include(producto => producto.Impuesto)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();

        ViewBag.EstadoFiltro = estado ?? string.Empty;
        ViewBag.TotalProductos = todos.Count;
        ViewBag.TotalUnidades = todos.Sum(producto => producto.Existencia);
        ViewBag.ValorTotalHnl = todos.Sum(producto => producto.Precio * producto.Existencia);
        ViewBag.BajoStockCount = todos.Count(producto => producto.Existencia <= producto.ExistenciaMinima);
        ViewBag.AgotadosCount = todos.Count(producto => producto.Existencia == 0);

        var filtrados = estado switch
        {
            "agotado" => todos.Where(producto => producto.Existencia == 0).ToList(),
            "bajo" => todos.Where(producto => producto.Existencia <= producto.ExistenciaMinima).ToList(),
            "optimo" => todos.Where(producto => producto.Existencia > producto.ExistenciaMinima).ToList(),
            _ => todos
        };

        return View(filtrados);
    }

    public async Task<IActionResult> Create()
    {
        await CargarImpuestosAsync();
        return View(new Producto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        producto.Codigo = producto.Codigo.Trim();
        producto.Nombre = producto.Nombre.Trim();
        if (!await CodigoDisponibleAsync(producto.Codigo))
        {
            ModelState.AddModelError(nameof(producto.Codigo), "Ya existe un producto con ese código.");
        }

        var impuesto = await _context.Impuestos
            .SingleOrDefaultAsync(item => item.Id == producto.ImpuestoId && item.Activo);
        if (impuesto == null)
        {
            ModelState.AddModelError(nameof(producto.ImpuestoId), "Seleccione un impuesto activo.");
        }

        if (!ModelState.IsValid)
        {
            await CargarImpuestosAsync(producto.ImpuestoId);
            return View(producto);
        }

        producto.Impuesto = impuesto!;
        producto.Exento = impuesto!.TasaPorcentaje == 0;
        _context.Add(producto);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Producto \"{producto.Nombre}\" creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound();
        }

        await CargarImpuestosAsync(producto.ImpuestoId);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return NotFound();
        }

        var existente = await _context.Productos.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        producto.Codigo = producto.Codigo.Trim();
        producto.Nombre = producto.Nombre.Trim();
        if (!await CodigoDisponibleAsync(producto.Codigo, producto.Id))
        {
            ModelState.AddModelError(nameof(producto.Codigo), "Ya existe un producto con ese código.");
        }

        var impuesto = await _context.Impuestos
            .SingleOrDefaultAsync(item => item.Id == producto.ImpuestoId &&
                                         (item.Activo || item.Id == existente.ImpuestoId));
        if (impuesto == null)
        {
            ModelState.AddModelError(nameof(producto.ImpuestoId),
                "Seleccione un impuesto activo o conserve el impuesto actual.");
        }

        if (!ModelState.IsValid)
        {
            await CargarImpuestosAsync(producto.ImpuestoId);
            return View(producto);
        }

        existente.Codigo = producto.Codigo;
        existente.Nombre = producto.Nombre;
        existente.Precio = producto.Precio;
        existente.Existencia = producto.Existencia;
        existente.ExistenciaMinima = producto.ExistenciaMinima;
        existente.ImpuestoId = impuesto!.Id;
        existente.Impuesto = impuesto;
        existente.Exento = impuesto.TasaPorcentaje == 0;
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Producto \"{existente.Nombre}\" actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .Include(item => item.Impuesto)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto != null)
        {
            var tieneMovimientos = await _context.DetallesVenta.AnyAsync(detalle => detalle.ProductoId == id) ||
                                   await _context.DetallesCompra.AnyAsync(detalle => detalle.ProductoId == id);
            if (tieneMovimientos)
            {
                TempData["Error"] = "No se puede eliminar un producto incluido en compras o ventas registradas.";
                return RedirectToAction(nameof(Index));
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Producto \"{producto.Nombre}\" eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CodigoDisponibleAsync(string codigo, int? productoId = null)
    {
        return !await _context.Productos.AnyAsync(producto =>
            producto.Codigo == codigo &&
            (!productoId.HasValue || producto.Id != productoId.Value));
    }

    private async Task CargarImpuestosAsync(int? impuestoSeleccionado = null)
    {
        var impuestos = await _context.Impuestos
            .AsNoTracking()
            .Where(impuesto => impuesto.Activo || impuesto.Id == impuestoSeleccionado)
            .OrderBy(impuesto => impuesto.Nombre)
            .ToListAsync();

        ViewBag.Impuestos = impuestos.Select(impuesto => new SelectListItem(
            $"{impuesto.Nombre} ({impuesto.TasaPorcentaje:0.##}%)",
            impuesto.Id.ToString(),
            impuesto.Id == impuestoSeleccionado));
    }
}
