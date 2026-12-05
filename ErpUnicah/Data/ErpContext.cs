using ErpUnicah.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Data;

public class ErpContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public ErpContext(DbContextOptions<ErpContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> Usuarios => Set<ApplicationUser>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Impuesto> Impuestos => Set<Impuesto>();
    public DbSet<Moneda> Monedas => Set<Moneda>();
    public DbSet<MetodoPago> MetodosPago => Set<MetodoPago>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(usuario => usuario.NormalizedEmail)
            .HasDatabaseName("EmailIndex")
            .IsUnique();

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(usuario => usuario.Empleado)
            .WithOne(empleado => empleado.Usuario)
            .HasForeignKey<ApplicationUser>(usuario => usuario.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>()
            .Property(producto => producto.Codigo)
            .IsRequired();

        modelBuilder.Entity<Producto>()
            .HasIndex(producto => producto.Codigo)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .Property(producto => producto.Nombre)
            .IsRequired();

        modelBuilder.Entity<Cliente>()
            .Property(cliente => cliente.Nombre)
            .IsRequired();

        modelBuilder.Entity<Proveedor>()
            .HasIndex(proveedor => proveedor.RTN)
            .IsUnique();

        modelBuilder.Entity<Empleado>()
            .HasIndex(empleado => empleado.Identidad)
            .IsUnique();

        modelBuilder.Entity<Impuesto>()
            .HasIndex(impuesto => impuesto.Nombre)
            .IsUnique();

        modelBuilder.Entity<Impuesto>()
            .Property(impuesto => impuesto.TasaPorcentaje)
            .HasPrecision(5, 2);

        modelBuilder.Entity<Moneda>()
            .HasIndex(moneda => moneda.Codigo)
            .IsUnique();

        modelBuilder.Entity<MetodoPago>()
            .HasIndex(metodo => metodo.Nombre)
            .IsUnique();

        modelBuilder.Entity<Sucursal>()
            .HasIndex(sucursal => sucursal.Codigo)
            .IsUnique();

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.TipoCambio)
            .HasPrecision(18, 6);

        modelBuilder.Entity<Venta>()
            .Property(venta => venta.TipoCambio)
            .HasPrecision(18, 6);

        modelBuilder.Entity<Producto>()
            .HasOne(producto => producto.Impuesto)
            .WithMany(impuesto => impuesto.Productos)
            .HasForeignKey(producto => producto.ImpuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .Property(compra => compra.Estado)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Compra>()
            .HasIndex(compra => compra.NumeroCompra)
            .IsUnique();

        modelBuilder.Entity<Compra>()
            .HasIndex(compra => new { compra.ProveedorId, compra.NumeroFacturaProveedor })
            .IsUnique();

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Proveedor)
            .WithMany()
            .HasForeignKey(compra => compra.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Empleado)
            .WithMany()
            .HasForeignKey(compra => compra.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Moneda)
            .WithMany(moneda => moneda.Compras)
            .HasForeignKey(compra => compra.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.MetodoPago)
            .WithMany(metodo => metodo.Compras)
            .HasForeignKey(compra => compra.MetodoPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasOne(compra => compra.Sucursal)
            .WithMany(sucursal => sucursal.Compras)
            .HasForeignKey(compra => compra.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Compra>()
            .HasMany(compra => compra.Detalles)
            .WithOne(detalle => detalle.Compra)
            .HasForeignKey(detalle => detalle.CompraId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetalleCompra>()
            .HasOne(detalle => detalle.Producto)
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasIndex(venta => venta.NumeroFactura)
            .IsUnique();

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Cliente)
            .WithMany()
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Moneda)
            .WithMany(moneda => moneda.Ventas)
            .HasForeignKey(venta => venta.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.MetodoPago)
            .WithMany(metodo => metodo.Ventas)
            .HasForeignKey(venta => venta.MetodoPagoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasOne(venta => venta.Sucursal)
            .WithMany(sucursal => sucursal.Ventas)
            .HasForeignKey(venta => venta.SucursalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Venta>()
            .HasMany(venta => venta.Detalles)
            .WithOne(detalle => detalle.Venta)
            .HasForeignKey(detalle => detalle.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetalleVenta>()
            .HasOne(detalle => detalle.Producto)
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Producto>().HasData(
            new Producto
            {
                Id = 1,
                Codigo = "EDU-001",
                Nombre = "Cuaderno universitario",
                Precio = 45.50m,
                Exento = false,
                ImpuestoId = 1,
                Existencia = 25,
                ExistenciaMinima = 10
            },
            new Producto
            {
                Id = 2,
                Codigo = "EDU-002",
                Nombre = "Lapicero azul",
                Precio = 12.75m,
                Exento = true,
                ImpuestoId = 3,
                Existencia = 8,
                ExistenciaMinima = 10
            },
            new Producto
            {
                Id = 3,
                Codigo = "EDU-003",
                Nombre = "Libro de Matemática",
                Precio = 320.00m,
                Exento = false,
                ImpuestoId = 1,
                Existencia = 5,
                ExistenciaMinima = 5
            },
            new Producto
            {
                Id = 4,
                Codigo = "EDU-004",
                Nombre = "Juego de reglas",
                Precio = 85.00m,
                Exento = true,
                ImpuestoId = 3,
                Existencia = 18,
                ExistenciaMinima = 6
            },
            new Producto
            {
                Id = 5,
                Codigo = "EDU-005",
                Nombre = "Mochila escolar",
                Precio = 650.00m,
                Exento = false,
                ImpuestoId = 1,
                Existencia = 3,
                ExistenciaMinima = 4
            }
        );

        modelBuilder.Entity<Impuesto>().HasData(
            new Impuesto { Id = 1, Nombre = "IVA general", TasaPorcentaje = 15m, Activo = true },
            new Impuesto { Id = 2, Nombre = "Impuesto alcohol", TasaPorcentaje = 18m, Activo = true },
            new Impuesto { Id = 3, Nombre = "Exento", TasaPorcentaje = 0m, Activo = true }
        );

        modelBuilder.Entity<Moneda>().HasData(
            new Moneda { Id = 1, Codigo = "HNL", Nombre = "Lempira hondureño", Simbolo = "L", Activa = true },
            new Moneda { Id = 2, Codigo = "USD", Nombre = "Dólar estadounidense", Simbolo = "$", Activa = true }
        );

        modelBuilder.Entity<MetodoPago>().HasData(
            new MetodoPago { Id = 1, Nombre = "Efectivo", Activo = true },
            new MetodoPago { Id = 2, Nombre = "Tarjeta", Activo = true },
            new MetodoPago { Id = 3, Nombre = "Transferencia", Activo = true }
        );

        modelBuilder.Entity<Sucursal>().HasData(
            new Sucursal
            {
                Id = 1,
                Codigo = "SUC-001",
                Nombre = "Sucursal principal",
                Activa = true
            }
        );
    }
}
