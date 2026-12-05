using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class MetodosPagoController : Controller
{
    private readonly ErpContext _context;

    public MetodosPagoController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var metodos = await _context.MetodosPago.AsNoTracking()
            .OrderBy(metodo => metodo.Nombre)
            .ToListAsync();
        return View(metodos);
    }

    public IActionResult Create() => View(new MetodoPago());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MetodoPago metodo)
    {
        metodo.Nombre = metodo.Nombre.Trim();
        if (await _context.MetodosPago.AnyAsync(item => item.Nombre == metodo.Nombre))
        {
            ModelState.AddModelError(nameof(metodo.Nombre), "Ya existe un método con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(metodo);
        }

        _context.MetodosPago.Add(metodo);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var metodo = await _context.MetodosPago.FindAsync(id);
        return metodo == null ? NotFound() : View(metodo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MetodoPago metodo)
    {
        if (id != metodo.Id)
        {
            return NotFound();
        }

        var existente = await _context.MetodosPago.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        metodo.Nombre = metodo.Nombre.Trim();
        if (await _context.MetodosPago.AnyAsync(item => item.Nombre == metodo.Nombre && item.Id != id))
        {
            ModelState.AddModelError(nameof(metodo.Nombre), "Ya existe un método con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(metodo);
        }

        existente.Nombre = metodo.Nombre;
        existente.Activo = metodo.Activo;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var metodo = await _context.MetodosPago.FindAsync(id);
        return metodo == null ? NotFound() : View(metodo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var metodo = await _context.MetodosPago.FindAsync(id);
        if (metodo == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Compras.AnyAsync(compra => compra.MetodoPagoId == id) ||
            await _context.Ventas.AnyAsync(venta => venta.MetodoPagoId == id))
        {
            TempData["Error"] = "No se puede eliminar un método usado en operaciones. Puede desactivarlo.";
            return RedirectToAction(nameof(Index));
        }

        _context.MetodosPago.Remove(metodo);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
