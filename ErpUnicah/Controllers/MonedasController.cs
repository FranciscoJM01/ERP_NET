using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class MonedasController : Controller
{
    private readonly ErpContext _context;

    public MonedasController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var monedas = await _context.Monedas.AsNoTracking()
            .OrderBy(moneda => moneda.Codigo)
            .ToListAsync();
        return View(monedas);
    }

    public IActionResult Create() => View(new Moneda());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Moneda moneda)
    {
        moneda.Codigo = moneda.Codigo.Trim().ToUpperInvariant();
        moneda.Nombre = moneda.Nombre.Trim();
        moneda.Simbolo = moneda.Simbolo.Trim();
        if (await _context.Monedas.AnyAsync(item => item.Codigo == moneda.Codigo))
        {
            ModelState.AddModelError(nameof(moneda.Codigo), "Ya existe una moneda con ese código.");
        }

        if (!ModelState.IsValid)
        {
            return View(moneda);
        }

        _context.Monedas.Add(moneda);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moneda = await _context.Monedas.FindAsync(id);
        return moneda == null ? NotFound() : View(moneda);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Moneda moneda)
    {
        if (id != moneda.Id)
        {
            return NotFound();
        }

        var existente = await _context.Monedas.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        moneda.Codigo = moneda.Codigo.Trim().ToUpperInvariant();
        moneda.Nombre = moneda.Nombre.Trim();
        moneda.Simbolo = moneda.Simbolo.Trim();
        if (existente.Codigo == "HNL" && (moneda.Codigo != "HNL" || !moneda.Activa))
        {
            ModelState.AddModelError(nameof(moneda.Codigo), "HNL es la moneda base y debe permanecer activa.");
        }

        if (await _context.Monedas.AnyAsync(item => item.Codigo == moneda.Codigo && item.Id != id))
        {
            ModelState.AddModelError(nameof(moneda.Codigo), "Ya existe una moneda con ese código.");
        }

        if (!ModelState.IsValid)
        {
            return View(moneda);
        }

        existente.Codigo = moneda.Codigo;
        existente.Nombre = moneda.Nombre;
        existente.Simbolo = moneda.Simbolo;
        existente.Activa = moneda.Activa;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var moneda = await _context.Monedas.FindAsync(id);
        return moneda == null ? NotFound() : View(moneda);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var moneda = await _context.Monedas.FindAsync(id);
        if (moneda == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (moneda.Codigo == "HNL" ||
            await _context.Compras.AnyAsync(compra => compra.MonedaId == id) ||
            await _context.Ventas.AnyAsync(venta => venta.MonedaId == id))
        {
            TempData["Error"] = "La moneda base o una moneda usada en operaciones no se puede eliminar. Puede desactivarla.";
            return RedirectToAction(nameof(Index));
        }

        _context.Monedas.Remove(moneda);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
