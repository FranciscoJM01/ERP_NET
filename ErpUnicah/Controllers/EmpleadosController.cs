using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class EmpleadosController : Controller
{
    private const long MaximumPhotoSize = 5 * 1024 * 1024;
    private const string PhotoDirectory = "/uploads/empleados/";

    private readonly ErpContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<EmpleadosController> _logger;

    public EmpleadosController(
        ErpContext context,
        IWebHostEnvironment environment,
        ILogger<EmpleadosController> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var empleados = await _context.Empleados
            .OrderBy(empleado => empleado.Nombre)
            .ToListAsync();

        return View(empleados);
    }

    public IActionResult Create()
    {
        return View(new EmpleadoFormularioViewModel
        {
            FechaNacimiento = DateTime.Today,
            Activo = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaximumPhotoSize + 128 * 1024)]
    public async Task<IActionResult> Create(EmpleadoFormularioViewModel formulario)
    {
        if (!await IdentidadDisponibleAsync(formulario.Identidad))
        {
            ModelState.AddModelError(nameof(formulario.Identidad), "Ya existe un empleado con esa identidad.");
        }

        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var fotografia = await GuardarFotografiaAsync(formulario.Fotografia);
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var empleado = new Empleado
        {
            Identidad = formulario.Identidad,
            Nombre = formulario.Nombre,
            Direccion = formulario.Direccion,
            Correo = formulario.Correo,
            Telefono = formulario.Telefono,
            Sexo = formulario.Sexo,
            FechaNacimiento = formulario.FechaNacimiento,
            Activo = formulario.Activo,
            Fotografia = fotografia
        };

        _context.Empleados.Add(empleado);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            EliminarFotografia(fotografia);
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        return View(CrearFormulario(empleado));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaximumPhotoSize + 128 * 1024)]
    public async Task<IActionResult> Edit(int id, EmpleadoFormularioViewModel formulario)
    {
        if (id != formulario.Id)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        formulario.FotografiaActual = empleado.Fotografia;
        if (!await IdentidadDisponibleAsync(formulario.Identidad, empleado.Id))
        {
            ModelState.AddModelError(nameof(formulario.Identidad), "Ya existe un empleado con esa identidad.");
        }

        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var fotografiaNueva = await GuardarFotografiaAsync(formulario.Fotografia);
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        empleado.Identidad = formulario.Identidad;
        empleado.Nombre = formulario.Nombre;
        empleado.Direccion = formulario.Direccion;
        empleado.Correo = formulario.Correo;
        empleado.Telefono = formulario.Telefono;
        empleado.Sexo = formulario.Sexo;
        empleado.FechaNacimiento = formulario.FechaNacimiento;
        empleado.Activo = formulario.Activo;
        if (fotografiaNueva != null)
        {
            empleado.Fotografia = fotografiaNueva;
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            EliminarFotografia(fotografiaNueva);
            throw;
        }

        if (fotografiaNueva != null)
        {
            EliminarFotografia(formulario.FotografiaActual);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null)
        {
            return NotFound();
        }

        ViewBag.UsuarioAsignado = await _context.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.EmpleadoId == empleado.Id)
            .Select(usuario => usuario.Email)
            .SingleOrDefaultAsync();
        return View(empleado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado != null)
        {
            if (await _context.Usuarios.AnyAsync(usuario => usuario.EmpleadoId == empleado.Id))
            {
                TempData["Error"] = "No se puede eliminar un empleado asociado a una cuenta. Desactive la cuenta o vincúlela a otro empleado primero.";
                return RedirectToAction(nameof(Index));
            }

            if (await _context.Compras.AnyAsync(compra => compra.EmpleadoId == empleado.Id))
            {
                TempData["Error"] = "No se puede eliminar un empleado con compras registradas. Puede desactivarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();
            EliminarFotografia(empleado.Fotografia);
            TempData["Mensaje"] = $"Empleado \"{empleado.Nombre}\" eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> IdentidadDisponibleAsync(string identidad, int? empleadoId = null)
    {
        return !await _context.Empleados.AnyAsync(empleado =>
            empleado.Identidad == identidad &&
            (!empleadoId.HasValue || empleado.Id != empleadoId.Value));
    }

    private async Task<string?> GuardarFotografiaAsync(IFormFile? fotografia)
    {
        if (fotografia == null || fotografia.Length == 0)
        {
            return null;
        }

        if (fotografia.Length > MaximumPhotoSize)
        {
            ModelState.AddModelError(nameof(EmpleadoFormularioViewModel.Fotografia),
                "La fotografía no puede superar los 5 MB.");
            return null;
        }

        var extension = Path.GetExtension(fotografia.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp") ||
            !await TieneFirmaDeImagenValidaAsync(fotografia, extension))
        {
            ModelState.AddModelError(nameof(EmpleadoFormularioViewModel.Fotografia),
                "Seleccione una imagen JPG, PNG o WebP válida.");
            return null;
        }

        var nombreArchivo = $"{Guid.NewGuid():N}{extension}";
        var directorio = Path.Combine(ObtenerRutaWebRoot(), "uploads", "empleados");
        var rutaArchivo = Path.Combine(directorio, nombreArchivo);

        try
        {
            Directory.CreateDirectory(directorio);
            await using var destino = new FileStream(
                rutaArchivo,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None);
            await fotografia.CopyToAsync(destino);
            return $"{PhotoDirectory}{nombreArchivo}";
        }
        catch (IOException exception)
        {
            EliminarFotografia($"{PhotoDirectory}{nombreArchivo}");
            _logger.LogError(exception, "No se pudo guardar la fotografía del empleado.");
            ModelState.AddModelError(nameof(EmpleadoFormularioViewModel.Fotografia),
                "No se pudo guardar la fotografía. Intente de nuevo.");
            return null;
        }
        catch (UnauthorizedAccessException exception)
        {
            EliminarFotografia($"{PhotoDirectory}{nombreArchivo}");
            _logger.LogError(exception, "No hay permisos para guardar la fotografía del empleado.");
            ModelState.AddModelError(nameof(EmpleadoFormularioViewModel.Fotografia),
                "No se pudo guardar la fotografía. Intente de nuevo.");
            return null;
        }
    }

    private static async Task<bool> TieneFirmaDeImagenValidaAsync(IFormFile fotografia, string extension)
    {
        var encabezado = new byte[12];
        await using var stream = fotografia.OpenReadStream();
        var bytesLeidos = await stream.ReadAsync(encabezado.AsMemory());
        var bytes = encabezado.AsSpan(0, bytesLeidos);

        return extension switch
        {
            ".jpg" or ".jpeg" => bytes.Length >= 3 &&
                                 bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF,
            ".png" => bytes.Length >= 8 &&
                      bytes[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => bytes.Length >= 12 &&
                       bytes[..4].SequenceEqual("RIFF"u8) &&
                       bytes[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private string ObtenerRutaWebRoot()
    {
        return _environment.WebRootPath ??
               Path.Combine(_environment.ContentRootPath, "wwwroot");
    }

    private void EliminarFotografia(string? rutaRelativa)
    {
        if (string.IsNullOrWhiteSpace(rutaRelativa) ||
            !rutaRelativa.StartsWith(PhotoDirectory, StringComparison.Ordinal))
        {
            return;
        }

        var nombreArchivo = rutaRelativa[PhotoDirectory.Length..];
        if (string.IsNullOrWhiteSpace(nombreArchivo) ||
            Path.GetFileName(nombreArchivo) != nombreArchivo)
        {
            return;
        }

        var rutaArchivo = Path.Combine(ObtenerRutaWebRoot(), "uploads", "empleados", nombreArchivo);
        try
        {
            if (System.IO.File.Exists(rutaArchivo))
            {
                System.IO.File.Delete(rutaArchivo);
            }
        }
        catch (IOException exception)
        {
            _logger.LogWarning(exception, "No se pudo eliminar la fotografía {Fotografia}.", rutaRelativa);
        }
        catch (UnauthorizedAccessException exception)
        {
            _logger.LogWarning(exception, "No hay permisos para eliminar la fotografía {Fotografia}.", rutaRelativa);
        }
    }

    private static EmpleadoFormularioViewModel CrearFormulario(Empleado empleado)
    {
        return new EmpleadoFormularioViewModel
        {
            Id = empleado.Id,
            Identidad = empleado.Identidad,
            Nombre = empleado.Nombre,
            Direccion = empleado.Direccion,
            Correo = empleado.Correo,
            Telefono = empleado.Telefono,
            Sexo = empleado.Sexo,
            FechaNacimiento = empleado.FechaNacimiento,
            Activo = empleado.Activo,
            FotografiaActual = empleado.Fotografia
        };
    }
}
