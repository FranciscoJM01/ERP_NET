using ErpUnicah.Data;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class ClientesController : Controller
{
    private readonly ErpContext _context;

    public ClientesController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.Nombre)
            .ToListAsync();

        return View(clientes);
    }

    public IActionResult Create()
    {
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        cliente.Nombre = cliente.Nombre.Trim();
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Cliente \"{cliente.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return NotFound();
        }

        cliente.Nombre = cliente.Nombre.Trim();
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
        TempData["Mensaje"] = $"Cliente \"{cliente.Nombre}\" actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente != null)
        {
            if (await _context.Ventas.AnyAsync(venta => venta.ClienteId == id))
            {
                TempData["Error"] = "No se puede eliminar un cliente que ya tiene ventas registradas. Puede desactivarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Cliente \"{cliente.Nombre}\" eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }
}
