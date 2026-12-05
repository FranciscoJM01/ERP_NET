using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ProveedoresController : Controller
{
    private readonly ErpContext _context;

    public ProveedoresController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var proveedores = await _context.Proveedores
            .AsNoTracking()
            .OrderBy(proveedor => proveedor.Nombre)
            .ToListAsync();

        return View(proveedores);
    }

    public IActionResult Create()
    {
        return View(new Proveedor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Proveedor proveedor)
    {
        proveedor.RTN = proveedor.RTN.Trim();
        proveedor.Nombre = proveedor.Nombre.Trim();
        if (!await RtnDisponibleAsync(proveedor.RTN))
        {
            ModelState.AddModelError(nameof(proveedor.RTN), "Ya existe un proveedor con ese RTN.");
        }

        if (!ModelState.IsValid)
        {
            return View(proveedor);
        }

        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Proveedor \"{proveedor.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null)
        {
            return NotFound();
        }

        return View(proveedor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Proveedor proveedor)
    {
        if (id != proveedor.Id)
        {
            return NotFound();
        }

        var existente = await _context.Proveedores.FindAsync(id);
        if (existente == null)
        {
            return NotFound();
        }

        proveedor.RTN = proveedor.RTN.Trim();
        proveedor.Nombre = proveedor.Nombre.Trim();
        if (!await RtnDisponibleAsync(proveedor.RTN, proveedor.Id))
        {
            ModelState.AddModelError(nameof(proveedor.RTN), "Ya existe un proveedor con ese RTN.");
        }

        if (!ModelState.IsValid)
        {
            return View(proveedor);
        }

        existente.RTN = proveedor.RTN;
        existente.Nombre = proveedor.Nombre;
        existente.Categoria = proveedor.Categoria;
        existente.SitioWeb = proveedor.SitioWeb;
        existente.CorreoElectronico = proveedor.CorreoElectronico;
        existente.Telefono = proveedor.Telefono;
        existente.Direccion = proveedor.Direccion;
        existente.Activo = proveedor.Activo;

        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Proveedor \"{existente.Nombre}\" actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor == null)
        {
            return NotFound();
        }

        return View(proveedor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proveedor = await _context.Proveedores.FindAsync(id);
        if (proveedor != null)
        {
            if (await _context.Compras.AnyAsync(compra => compra.ProveedorId == id))
            {
                TempData["Error"] = "No se puede eliminar un proveedor con compras registradas. Puede desactivarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.Proveedores.Remove(proveedor);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Proveedor \"{proveedor.Nombre}\" eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> RtnDisponibleAsync(string rtn, int? proveedorId = null)
    {
        return !await _context.Proveedores.AnyAsync(proveedor =>
            proveedor.RTN == rtn &&
            (!proveedorId.HasValue || proveedor.Id != proveedorId.Value));
    }
}
