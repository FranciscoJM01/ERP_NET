using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ImpuestosController : Controller
{
    private readonly ErpContext _context;

    public ImpuestosController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var impuestos = await _context.Impuestos
            .AsNoTracking()
            .OrderBy(impuesto => impuesto.Nombre)
            .ToListAsync();

        return View(impuestos);
    }

    public IActionResult Create()
    {
        return View(new Impuesto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Impuesto impuesto)
    {
        if (await _context.Impuestos.AnyAsync(item => item.Nombre == impuesto.Nombre))
        {
            ModelState.AddModelError(nameof(impuesto.Nombre), "Ya existe un impuesto con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(impuesto);
        }

        _context.Impuestos.Add(impuesto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos.FindAsync(id);
        return impuesto == null ? NotFound() : View(impuesto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Impuesto impuesto)
    {
        if (id != impuesto.Id)
        {
            return NotFound();
        }

        var existente = await _context.Impuestos.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        if (await _context.Impuestos.AnyAsync(item =>
                item.Nombre == impuesto.Nombre && item.Id != impuesto.Id))
        {
            ModelState.AddModelError(nameof(impuesto.Nombre), "Ya existe un impuesto con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(impuesto);
        }

        existente.Nombre = impuesto.Nombre;
        existente.TasaPorcentaje = impuesto.TasaPorcentaje;
        existente.Activo = impuesto.Activo;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var impuesto = await _context.Impuestos.FindAsync(id);
        return impuesto == null ? NotFound() : View(impuesto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var impuesto = await _context.Impuestos.FindAsync(id);
        if (impuesto == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Productos.AnyAsync(producto => producto.ImpuestoId == id))
        {
            TempData["Error"] = "No se puede eliminar un impuesto asignado a productos. Puede desactivarlo.";
            return RedirectToAction(nameof(Index));
        }

        _context.Impuestos.Remove(impuesto);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
