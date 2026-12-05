using System.ComponentModel.DataAnnotations;
using System.Globalization;
using ErpUnicah.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Data;

public static class IdentitySeeder
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger)
    {
        await using var scope = services.CreateAsyncScope();
        var serviceProvider = scope.ServiceProvider;
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ErpContext>();

        foreach (var roleName in RolesAplicacion.Todos)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole<int>(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"No se pudo crear el rol {roleName}: {string.Join("; ", result.Errors.Select(error => error.Description))}");
            }
        }

        var email = configuration["BootstrapAdmin:Email"]?.Trim();
        var password = configuration["BootstrapAdmin:Password"];
        var employeeIdValue = configuration["BootstrapAdmin:EmployeeId"];
        var hasBootstrapValues = !string.IsNullOrWhiteSpace(email) ||
                                 !string.IsNullOrWhiteSpace(password) ||
                                 !string.IsNullOrWhiteSpace(employeeIdValue);
        var administradores = await userManager.GetUsersInRoleAsync(RolesAplicacion.Administrador);

        if (!hasBootstrapValues)
        {
            if (administradores.Count == 0)
            {
                logger.LogWarning(
                    "No hay usuarios administradores. Configure BootstrapAdmin:Email, BootstrapAdmin:Password y BootstrapAdmin:EmployeeId en User Secrets o variables de entorno.");
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(employeeIdValue) ||
            !int.TryParse(employeeIdValue, NumberStyles.None, CultureInfo.InvariantCulture, out var employeeId) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            throw new InvalidOperationException(
                "La configuración BootstrapAdmin requiere un correo válido, una contraseña y un EmployeeId numérico.");
        }

        if (administradores.Count > 0)
        {
            return;
        }

        if (await userManager.FindByEmailAsync(email) != null)
        {
            throw new InvalidOperationException(
                "El correo configurado para BootstrapAdmin ya pertenece a un usuario que no es administrador.");
        }

        var empleado = await context.Empleados
            .SingleOrDefaultAsync(item => item.Id == employeeId && item.Activo);
        if (empleado == null)
        {
            throw new InvalidOperationException(
                $"No existe un empleado activo con Id {employeeId} para vincular al administrador inicial.");
        }

        if (await context.Usuarios.AnyAsync(usuario => usuario.EmpleadoId == employeeId))
        {
            throw new InvalidOperationException(
                $"El empleado {employeeId} ya está asociado a una cuenta de usuario.");
        }

        await using var transaction = await context.Database.BeginTransactionAsync();
        var administrador = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            EmpleadoId = empleado.Id,
            Activo = true,
            LockoutEnabled = true
        };
        var createResult = await userManager.CreateAsync(administrador, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"No se pudo crear el administrador inicial: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
        }

        var roleResult = await userManager.AddToRoleAsync(administrador, RolesAplicacion.Administrador);
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"No se pudo asignar el rol de administrador: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
        }

        await transaction.CommitAsync();
        logger.LogInformation("Se creó el usuario administrador inicial {Email}.", email);
    }
}
