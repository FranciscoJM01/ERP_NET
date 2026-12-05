using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ErpUnicah.Models;

public class ApplicationUser : IdentityUser<int>
{
    [Range(1, int.MaxValue)]
    public int EmpleadoId { get; set; }

    public Empleado Empleado { get; set; } = null!;

    public bool Activo { get; set; } = true;
}
