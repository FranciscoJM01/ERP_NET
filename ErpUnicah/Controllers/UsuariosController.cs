using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

[Authorize(Roles = RolesAplicacion.Administrador)]
public class UsuariosController : Controller
{
    private readonly ErpContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsuariosController(ErpContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var usuarios = await _userManager.Users
            .AsNoTracking()
            .Include(usuario => usuario.Empleado)
            .OrderBy(usuario => usuario.Email)
            .ToListAsync();

        var resultado = new List<UsuarioListaViewModel>(usuarios.Count);
        foreach (var usuario in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(usuario);
            resultado.Add(new UsuarioListaViewModel
            {
                Id = usuario.Id,
                Correo = usuario.Email ?? string.Empty,
                NombreEmpleado = usuario.Empleado.Nombre,
                Rol = string.Join(", ", roles),
                Activo = usuario.Activo
            });
        }

        return View(resultado);
    }

    public async Task<IActionResult> Create()
    {
        var formulario = new CrearUsuarioViewModel();
        await CargarOpcionesCrearAsync(formulario);
        return View(formulario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CrearUsuarioViewModel formulario)
    {
        formulario.Correo = formulario.Correo.Trim();
        ValidarRol(formulario.Rol);
        var empleado = await _context.Empleados
            .SingleOrDefaultAsync(item => item.Id == formulario.EmpleadoId && item.Activo);
        if (empleado == null)
        {
            ModelState.AddModelError(nameof(formulario.EmpleadoId), "Seleccione un empleado activo.");
        }
        else if (await _userManager.Users.AnyAsync(usuario => usuario.EmpleadoId == empleado.Id))
        {
            ModelState.AddModelError(nameof(formulario.EmpleadoId), "Este empleado ya tiene una cuenta.");
        }

        if (!ModelState.IsValid)
        {
            await CargarOpcionesCrearAsync(formulario);
            return View(formulario);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var usuarioNuevo = new ApplicationUser
        {
            UserName = formulario.Correo,
            Email = formulario.Correo,
            EmpleadoId = empleado!.Id,
            Activo = true,
            LockoutEnabled = true
        };
        var createResult = await _userManager.CreateAsync(usuarioNuevo, formulario.Contrasena);
        if (!createResult.Succeeded)
        {
            AddIdentityErrors(createResult);
            await CargarOpcionesCrearAsync(formulario);
            return View(formulario);
        }

        var roleResult = await _userManager.AddToRoleAsync(usuarioNuevo, formulario.Rol);
        if (!roleResult.Succeeded)
        {
            AddIdentityErrors(roleResult);
            await _userManager.DeleteAsync(usuarioNuevo);
            await CargarOpcionesCrearAsync(formulario);
            return View(formulario);
        }

        await transaction.CommitAsync();
        TempData["Mensaje"] = "La cuenta de usuario se creó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usuario = await _userManager.Users
            .Include(item => item.Empleado)
            .SingleOrDefaultAsync(item => item.Id == id);
        if (usuario == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(usuario);
        var formulario = new EditarUsuarioViewModel
        {
            Id = usuario.Id,
            Correo = usuario.Email ?? string.Empty,
            EmpleadoId = usuario.EmpleadoId,
            Rol = roles.FirstOrDefault() ?? RolesAplicacion.Usuario,
            Activo = usuario.Activo
        };
        await CargarOpcionesEditarAsync(formulario);
        return View(formulario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditarUsuarioViewModel formulario)
    {
        if (id != formulario.Id)
        {
            return NotFound();
        }

        formulario.Correo = formulario.Correo.Trim();
        ValidarRol(formulario.Rol);
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados
            .SingleOrDefaultAsync(item =>
                item.Id == formulario.EmpleadoId &&
                (item.Activo || item.Id == usuario.EmpleadoId));
        if (empleado == null)
        {
            ModelState.AddModelError(nameof(formulario.EmpleadoId), "Seleccione un empleado activo.");
        }
        else if (await _userManager.Users.AnyAsync(item =>
                     item.EmpleadoId == empleado.Id && item.Id != usuario.Id))
        {
            ModelState.AddModelError(nameof(formulario.EmpleadoId), "Este empleado ya está asociado a otra cuenta.");
        }

        var usuarioCorreo = await _userManager.FindByEmailAsync(formulario.Correo);
        if (usuarioCorreo != null && usuarioCorreo.Id != usuario.Id)
        {
            ModelState.AddModelError(nameof(formulario.Correo), "Ya existe una cuenta con ese correo.");
        }

        var rolesActuales = await _userManager.GetRolesAsync(usuario);
        var esAdministrador = rolesActuales.Contains(RolesAplicacion.Administrador);
        var esUsuarioActual = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value == usuario.Id.ToString();
        if (esUsuarioActual && esAdministrador &&
            (formulario.Rol != RolesAplicacion.Administrador || !formulario.Activo))
        {
            ModelState.AddModelError(string.Empty, "No puede desactivar ni quitar el rol de administrador de su propia cuenta.");
        }

        if (esAdministrador &&
            (formulario.Rol != RolesAplicacion.Administrador || !formulario.Activo) &&
            await ContarAdministradoresActivosAsync(usuario.Id) == 0)
        {
            ModelState.AddModelError(string.Empty, "Debe quedar al menos un administrador activo.");
        }

        if (!ModelState.IsValid)
        {
            await CargarOpcionesEditarAsync(formulario, usuario.EmpleadoId);
            return View(formulario);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        usuario.Email = formulario.Correo;
        usuario.UserName = formulario.Correo;
        usuario.EmpleadoId = empleado!.Id;
        usuario.Activo = formulario.Activo;
        usuario.LockoutEnabled = true;
        usuario.LockoutEnd = formulario.Activo ? null : DateTimeOffset.MaxValue;
        usuario.AccessFailedCount = 0;

        var updateResult = await _userManager.UpdateAsync(usuario);
        if (!updateResult.Succeeded)
        {
            AddIdentityErrors(updateResult);
            await CargarOpcionesEditarAsync(formulario, usuario.EmpleadoId);
            return View(formulario);
        }

        if (!rolesActuales.Contains(formulario.Rol))
        {
            var addRoleResult = await _userManager.AddToRoleAsync(usuario, formulario.Rol);
            if (!addRoleResult.Succeeded)
            {
                AddIdentityErrors(addRoleResult);
                await CargarOpcionesEditarAsync(formulario, usuario.EmpleadoId);
                return View(formulario);
            }
        }

        var rolesQuitar = rolesActuales.Where(rol => rol != formulario.Rol).ToArray();
        if (rolesQuitar.Length > 0)
        {
            var removeRolesResult = await _userManager.RemoveFromRolesAsync(usuario, rolesQuitar);
            if (!removeRolesResult.Succeeded)
            {
                AddIdentityErrors(removeRolesResult);
                await CargarOpcionesEditarAsync(formulario, usuario.EmpleadoId);
                return View(formulario);
            }
        }

        await _userManager.UpdateSecurityStampAsync(usuario);
        await transaction.CommitAsync();
        TempData["Mensaje"] = "Los cambios del usuario se guardaron correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> RestablecerContrasena(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usuario = await _userManager.FindByIdAsync(id.Value.ToString());
        return usuario == null
            ? NotFound()
            : View(new RestablecerContrasenaViewModel { Id = usuario.Id, Correo = usuario.Email ?? string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerContrasena(int id, RestablecerContrasenaViewModel formulario)
    {
        if (id != formulario.Id)
        {
            return NotFound();
        }

        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario == null)
        {
            return NotFound();
        }

        formulario.Correo = usuario.Email ?? string.Empty;
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
        var result = await _userManager.ResetPasswordAsync(usuario, token, formulario.NuevaContrasena);
        if (!result.Succeeded)
        {
            AddIdentityErrors(result);
            return View(formulario);
        }

        await _userManager.UpdateSecurityStampAsync(usuario);
        TempData["Mensaje"] = "La contraseña se restableció correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarOpcionesCrearAsync(CrearUsuarioViewModel formulario)
    {
        var empleadosOcupados = _userManager.Users.Select(usuario => usuario.EmpleadoId);
        var empleados = await _context.Empleados
            .AsNoTracking()
            .Where(empleado => empleado.Activo && !empleadosOcupados.Contains(empleado.Id))
            .OrderBy(empleado => empleado.Nombre)
            .ToListAsync();
        formulario.Empleados = empleados.Select(empleado => new SelectListItem(
            $"{empleado.Nombre} ({empleado.Identidad})",
            empleado.Id.ToString(),
            empleado.Id == formulario.EmpleadoId));
        formulario.Roles = CrearOpcionesRoles(formulario.Rol);
    }

    private async Task CargarOpcionesEditarAsync(EditarUsuarioViewModel formulario, int? empleadoActualId = null)
    {
        var empleadosOcupados = _userManager.Users
            .Where(usuario => usuario.Id != formulario.Id)
            .Select(usuario => usuario.EmpleadoId);
        var empleados = await _context.Empleados
            .AsNoTracking()
            .Where(empleado =>
                (empleado.Activo || empleado.Id == empleadoActualId) &&
                !empleadosOcupados.Contains(empleado.Id))
            .OrderBy(empleado => empleado.Nombre)
            .ToListAsync();
        formulario.Empleados = empleados.Select(empleado => new SelectListItem(
            $"{empleado.Nombre} ({empleado.Identidad})",
            empleado.Id.ToString(),
            empleado.Id == formulario.EmpleadoId));
        formulario.Roles = CrearOpcionesRoles(formulario.Rol);
    }

    private static IEnumerable<SelectListItem> CrearOpcionesRoles(string seleccionado)
    {
        return RolesAplicacion.Todos.Select(rol => new SelectListItem(rol, rol, rol == seleccionado));
    }

    private void ValidarRol(string rol)
    {
        if (!RolesAplicacion.Todos.Contains(rol))
        {
            ModelState.AddModelError(nameof(CrearUsuarioViewModel.Rol), "Seleccione un rol válido.");
        }
    }

    private async Task<int> ContarAdministradoresActivosAsync(int excluirUsuarioId)
    {
        var ids = await _userManager.GetUsersInRoleAsync(RolesAplicacion.Administrador);
        return ids.Count(usuario => usuario.Activo && usuario.Id != excluirUsuarioId);
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
