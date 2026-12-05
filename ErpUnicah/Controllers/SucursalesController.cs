using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class SucursalesController : Controller
{
    private readonly ErpContext _context;

    public SucursalesController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var sucursales = await _context.Sucursales.AsNoTracking()
            .OrderBy(sucursal => sucursal.Nombre)
            .ToListAsync();
        return View(sucursales);
    }

    public IActionResult Create() => View(new Sucursal());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Sucursal sucursal)
    {
        Normalizar(sucursal);
        if (await _context.Sucursales.AnyAsync(item => item.Codigo == sucursal.Codigo))
        {
            ModelState.AddModelError(nameof(sucursal.Codigo), "Ya existe una sucursal con ese código.");
        }

        if (!ModelState.IsValid)
        {
            return View(sucursal);
        }

        _context.Sucursales.Add(sucursal);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sucursal = await _context.Sucursales.FindAsync(id);
        return sucursal == null ? NotFound() : View(sucursal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Sucursal sucursal)
    {
        if (id != sucursal.Id)
        {
            return NotFound();
        }

        var existente = await _context.Sucursales.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        Normalizar(sucursal);
        if (await _context.Sucursales.AnyAsync(item => item.Codigo == sucursal.Codigo && item.Id != id))
        {
            ModelState.AddModelError(nameof(sucursal.Codigo), "Ya existe una sucursal con ese código.");
        }

        if (!ModelState.IsValid)
        {
            return View(sucursal);
        }

        existente.Codigo = sucursal.Codigo;
        existente.Nombre = sucursal.Nombre;
        existente.Direccion = sucursal.Direccion;
        existente.Telefono = sucursal.Telefono;
        existente.Correo = sucursal.Correo;
        existente.Activa = sucursal.Activa;
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sucursal = await _context.Sucursales.FindAsync(id);
        return sucursal == null ? NotFound() : View(sucursal);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sucursal = await _context.Sucursales.FindAsync(id);
        if (sucursal == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (await _context.Compras.AnyAsync(compra => compra.SucursalId == id) ||
            await _context.Ventas.AnyAsync(venta => venta.SucursalId == id))
        {
            TempData["Error"] = "No se puede eliminar una sucursal con operaciones asociadas. Puede desactivarla.";
            return RedirectToAction(nameof(Index));
        }

        _context.Sucursales.Remove(sucursal);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private static void Normalizar(Sucursal sucursal)
    {
        sucursal.Codigo = sucursal.Codigo.Trim().ToUpperInvariant();
        sucursal.Nombre = sucursal.Nombre.Trim();
        sucursal.Direccion = string.IsNullOrWhiteSpace(sucursal.Direccion) ? null : sucursal.Direccion.Trim();
        sucursal.Telefono = string.IsNullOrWhiteSpace(sucursal.Telefono) ? null : sucursal.Telefono.Trim();
        sucursal.Correo = string.IsNullOrWhiteSpace(sucursal.Correo) ? null : sucursal.Correo.Trim();
    }
}
