using System.Diagnostics;
using System.Globalization;
using ErpUnicah.Data;
using ErpUnicah.Models;
using ErpUnicah.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ErpUnicah.Controllers;

public class HomeController : Controller
{
    private readonly ErpContext _context;

    public HomeController(ErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ahora = DateTime.Now;
        var inicioMes = new DateTime(ahora.Year, ahora.Month, 1);
        var inicioMesAnterior = inicioMes.AddMonths(-1);
        var inicioPeriodo = inicioMes.AddMonths(-5);
        var finPeriodo = inicioMes.AddMonths(1);

        var ventasTodas = await _context.Ventas
            .AsNoTracking()
            .Select(venta => new
            {
                venta.Fecha,
                venta.Total,
                venta.TipoCambio,
                MetodoPago = venta.MetodoPago.Nombre,
                Sucursal = venta.Sucursal.Nombre
            })
            .ToListAsync();

        var ventasPeriodo = ventasTodas
            .Where(venta => venta.Fecha >= inicioPeriodo && venta.Fecha < finPeriodo)
            .ToList();

        var comprasPeriodo = await _context.Compras
            .AsNoTracking()
            .Where(compra => compra.Estado == EstadoCompra.Recibida &&
                             compra.FechaCompra >= inicioPeriodo &&
                             compra.FechaCompra < finPeriodo)
            .Select(compra => new { compra.FechaCompra, compra.Total, compra.TipoCambio })
            .ToListAsync();

        var comprasBorrador = await _context.Compras
            .AsNoTracking()
            .Where(compra => compra.Estado == EstadoCompra.Borrador)
            .Select(compra => new { compra.Total, compra.TipoCambio })
            .ToListAsync();

        var ventasPorMes = ventasPeriodo
            .GroupBy(venta => new { venta.Fecha.Year, venta.Fecha.Month })
            .ToDictionary(grupo => (grupo.Key.Year, grupo.Key.Month),
                grupo => grupo.Sum(venta => venta.Total * venta.TipoCambio));
        var comprasPorMes = comprasPeriodo
            .GroupBy(compra => new { compra.FechaCompra.Year, compra.FechaCompra.Month })
            .ToDictionary(grupo => (grupo.Key.Year, grupo.Key.Month),
                grupo => grupo.Sum(compra => compra.Total * compra.TipoCambio));

        var meses = Enumerable.Range(0, 6)
            .Select(desplazamiento => inicioPeriodo.AddMonths(desplazamiento))
            .Select(fecha => new
            {
                Fecha = fecha,
                Ventas = ventasPorMes.GetValueOrDefault((fecha.Year, fecha.Month)),
                Compras = comprasPorMes.GetValueOrDefault((fecha.Year, fecha.Month))
            })
            .ToList();
        var maximo = meses.SelectMany(mes => new[] { mes.Ventas, mes.Compras }).DefaultIfEmpty(0m).Max();
        var cultura = CultureInfo.GetCultureInfo("es-HN");

        var productos = await _context.Productos
            .AsNoTracking()
            .Select(producto => new
            {
                producto.Id,
                producto.Precio,
                producto.Existencia,
                producto.ExistenciaMinima
            })
            .ToListAsync();

        var productosTotal = productos.Count;
        var productosBajoStock = productos.Count(producto => producto.Existencia <= producto.ExistenciaMinima);
        var productosAgotados = productos.Count(producto => producto.Existencia == 0);
        var unidadesInventarioTotal = productos.Sum(producto => producto.Existencia);
        var valorInventarioHnl = productos.Sum(producto => producto.Precio * producto.Existencia);

        var stockCritico = await _context.Productos
            .AsNoTracking()
            .Where(producto => producto.Existencia <= producto.ExistenciaMinima)
            .OrderBy(producto => producto.Existencia)
            .ThenBy(producto => producto.Nombre)
            .Take(6)
            .ToListAsync();

        var ventasMesActual = ventasPeriodo
            .Where(venta => venta.Fecha >= inicioMes && venta.Fecha < finPeriodo)
            .ToList();
        var ventasMesAnterior = ventasPeriodo
            .Where(venta => venta.Fecha >= inicioMesAnterior && venta.Fecha < inicioMes)
            .ToList();

        var comprasMesActual = comprasPeriodo
            .Where(compra => compra.FechaCompra >= inicioMes && compra.FechaCompra < finPeriodo)
            .ToList();
        var comprasMesAnterior = comprasPeriodo
            .Where(compra => compra.FechaCompra >= inicioMesAnterior && compra.FechaCompra < inicioMes)
            .ToList();

        var ventasHnlMes = ventasMesActual.Sum(venta => venta.Total * venta.TipoCambio);
        var ventasHnlMesAnterior = ventasMesAnterior.Sum(venta => venta.Total * venta.TipoCambio);
        var comprasHnlMes = comprasMesActual.Sum(compra => compra.Total * compra.TipoCambio);
        var comprasHnlMesAnterior = comprasMesAnterior.Sum(compra => compra.Total * compra.TipoCambio);
        var ventasTotalesHnl = ventasTodas.Sum(venta => venta.Total * venta.TipoCambio);

        var detallesVentas = await _context.DetallesVenta
            .AsNoTracking()
            .Select(detalle => new
            {
                detalle.ProductoId,
                detalle.NombreProducto,
                Codigo = detalle.Producto.Codigo,
                detalle.Cantidad,
                TotalLineaHnl = ((detalle.PrecioUnitario * detalle.Cantidad) + detalle.Impuesto) * detalle.Venta.TipoCambio
            })
            .ToListAsync();

        var topProductosRaw = detallesVentas
            .GroupBy(detalle => new { detalle.ProductoId, detalle.NombreProducto, detalle.Codigo })
            .Select(grupo => new
            {
                grupo.Key.ProductoId,
                grupo.Key.NombreProducto,
                grupo.Key.Codigo,
                UnidadesVendidas = grupo.Sum(item => item.Cantidad),
                IngresosHnl = grupo.Sum(item => item.TotalLineaHnl)
            })
            .OrderByDescending(item => item.IngresosHnl)
            .ThenByDescending(item => item.UnidadesVendidas)
            .Take(5)
            .ToList();
        var topMax = topProductosRaw.Select(item => item.IngresosHnl).DefaultIfEmpty(0m).Max();

        var ventasPorMetodoPago = ventasTodas
            .GroupBy(venta => venta.MetodoPago)
            .Select(grupo =>
            {
                var monto = grupo.Sum(item => item.Total * item.TipoCambio);
                return new DashboardDistribucionViewModel
                {
                    Etiqueta = grupo.Key,
                    Cantidad = grupo.Count(),
                    MontoHnl = monto,
                    Porcentaje = ventasTotalesHnl <= 0
                        ? 0
                        : decimal.Round(monto * 100m / ventasTotalesHnl, 1)
                };
            })
            .OrderByDescending(item => item.MontoHnl)
            .ToList();

        var ventasPorSucursal = ventasTodas
            .GroupBy(venta => venta.Sucursal)
            .Select(grupo =>
            {
                var monto = grupo.Sum(item => item.Total * item.TipoCambio);
                return new DashboardDistribucionViewModel
                {
                    Etiqueta = grupo.Key,
                    Cantidad = grupo.Count(),
                    MontoHnl = monto,
                    Porcentaje = ventasTotalesHnl <= 0
                        ? 0
                        : decimal.Round(monto * 100m / ventasTotalesHnl, 1)
                };
            })
            .OrderByDescending(item => item.MontoHnl)
            .ToList();

        var productosEnBuenEstado = productosTotal - productosBajoStock;

        var viewModel = new DashboardViewModel
        {
            FechaActualizacion = ahora,
            ProductosTotal = productosTotal,
            ProductosBajoStock = productosBajoStock,
            ProductosAgotados = productosAgotados,
            UnidadesInventarioTotal = unidadesInventarioTotal,
            ValorInventarioHnl = valorInventarioHnl,
            ClientesActivos = await _context.Clientes.CountAsync(cliente => cliente.Activo),
            ProveedoresActivos = await _context.Proveedores.CountAsync(proveedor => proveedor.Activo),
            EmpleadosActivos = await _context.Empleados.CountAsync(empleado => empleado.Activo),
            SucursalesActivas = await _context.Sucursales.CountAsync(sucursal => sucursal.Activa),
            ImpuestosActivos = await _context.Impuestos.CountAsync(impuesto => impuesto.Activo),
            MonedasActivas = await _context.Monedas.CountAsync(moneda => moneda.Activa),
            MetodosPagoActivos = await _context.MetodosPago.CountAsync(metodo => metodo.Activo),
            UsuariosActivos = await _context.Usuarios.CountAsync(usuario => usuario.Activo),
            VentasCantidadMes = ventasMesActual.Count,
            ComprasCantidadMes = comprasMesActual.Count,
            VentasHnlMes = ventasHnlMes,
            ComprasHnlMes = comprasHnlMes,
            VentasHnlMesAnterior = ventasHnlMesAnterior,
            ComprasHnlMesAnterior = comprasHnlMesAnterior,
            VariacionVentasPorcentaje = CalcularVariacion(ventasHnlMes, ventasHnlMesAnterior),
            VariacionComprasPorcentaje = CalcularVariacion(comprasHnlMes, comprasHnlMesAnterior),
            BalanceNetoMesHnl = ventasHnlMes - comprasHnlMes,
            TicketPromedioMesHnl = ventasMesActual.Count == 0
                ? 0m
                : decimal.Round(ventasHnlMes / ventasMesActual.Count, 2, MidpointRounding.AwayFromZero),
            VentasTotalesCantidad = ventasTodas.Count,
            VentasTotalesHnl = ventasTotalesHnl,
            ComprasPendientesCantidad = comprasBorrador.Count,
            ComprasPendientesHnl = comprasBorrador.Sum(compra => compra.Total * compra.TipoCambio),
            ExistenciaSaludablePorcentaje = productosTotal == 0
                ? 0
                : decimal.Round(productosEnBuenEstado * 100m / productosTotal, 1),
            ChartMaximoHnl = maximo,
            StockCritico = stockCritico,
            Evolucion = meses.Select(mes => new DashboardMesViewModel
            {
                Etiqueta = cultura.DateTimeFormat.GetAbbreviatedMonthName(mes.Fecha.Month).ToUpper(cultura),
                VentasHnl = mes.Ventas,
                ComprasHnl = mes.Compras,
                VentasAltura = AlturaGrafica(mes.Ventas, maximo),
                ComprasAltura = AlturaGrafica(mes.Compras, maximo)
            }).ToList(),
            VentasRecientes = await _context.Ventas
                .AsNoTracking()
                .Include(venta => venta.Cliente)
                .Include(venta => venta.Moneda)
                .Include(venta => venta.Sucursal)
                .Include(venta => venta.MetodoPago)
                .OrderByDescending(venta => venta.Fecha)
                .Take(5)
                .ToListAsync(),
            ComprasRecientes = await _context.Compras
                .AsNoTracking()
                .Include(compra => compra.Proveedor)
                .Include(compra => compra.Moneda)
                .OrderByDescending(compra => compra.FechaRegistro)
                .Take(5)
                .ToListAsync(),
            TopProductos = topProductosRaw.Select(item => new DashboardTopProductoViewModel
            {
                ProductoId = item.ProductoId,
                Codigo = item.Codigo,
                Nombre = item.NombreProducto,
                UnidadesVendidas = item.UnidadesVendidas,
                IngresosHnl = item.IngresosHnl,
                Porcentaje = topMax <= 0 ? 0 : Math.Max(8, (int)decimal.Round(item.IngresosHnl * 100m / topMax, 0))
            }).ToList(),
            VentasPorMetodoPago = ventasPorMetodoPago,
            VentasPorSucursal = ventasPorSucursal
        };

        ViewData["Title"] = "Panel principal";
        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        ViewData["Title"] = "Acerca del sistema";
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static decimal? CalcularVariacion(decimal actual, decimal anterior)
    {
        if (anterior <= 0)
        {
            return actual > 0 ? 100m : null;
        }

        return decimal.Round((actual - anterior) * 100m / anterior, 1);
    }

    private static int AlturaGrafica(decimal valor, decimal maximo)
    {
        if (valor <= 0 || maximo <= 0)
        {
            return 0;
        }

        return Math.Max(5, (int)decimal.Round(valor * 100m / maximo, 0));
    }
}
