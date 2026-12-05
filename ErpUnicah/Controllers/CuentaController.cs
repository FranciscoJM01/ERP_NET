using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ErpUnicah.Controllers;

public class CuentaController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public CuentaController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult IniciarSesion(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new IniciarSesionViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> IniciarSesion(IniciarSesionViewModel formulario)
    {
        formulario.Correo = formulario.Correo.Trim();
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var usuario = await _userManager.FindByEmailAsync(formulario.Correo);
        if (usuario == null || !usuario.Activo)
        {
            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos, o cuenta desactivada.");
            return View(formulario);
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            usuario,
            formulario.Contrasena,
            formulario.Recordarme,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            return RedirectToLocal(formulario.ReturnUrl);
        }

        if (resultado.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente. Intente más tarde.");
            return View(formulario);
        }

        ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos, o cuenta desactivada.");
        return View(formulario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(IniciarSesion));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();

    [HttpGet]
    public IActionResult CambiarContrasena() => View(new CambiarContrasenaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarContrasena(CambiarContrasenaViewModel formulario)
    {
        if (!ModelState.IsValid)
        {
            return View(formulario);
        }

        var usuario = await _userManager.GetUserAsync(User);
        if (usuario == null || !usuario.Activo)
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(IniciarSesion));
        }

        var resultado = await _userManager.ChangePasswordAsync(
            usuario,
            formulario.ContrasenaActual,
            formulario.NuevaContrasena);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(formulario);
        }

        await _signInManager.RefreshSignInAsync(usuario);
        TempData["Mensaje"] = "La contraseña se cambió correctamente.";
        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");
    }
}
