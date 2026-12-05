namespace ErpUnicah.Models.ViewModels;

public class DashboardViewModel
{
    public DateTime FechaActualizacion { get; set; }
    public int ProductosTotal { get; set; }
    public int ProductosBajoStock { get; set; }
    public int ProductosAgotados { get; set; }
    public int UnidadesInventarioTotal { get; set; }
    public decimal ValorInventarioHnl { get; set; }

    public int ClientesActivos { get; set; }
    public int ProveedoresActivos { get; set; }
    public int EmpleadosActivos { get; set; }
    public int SucursalesActivas { get; set; }
    public int ImpuestosActivos { get; set; }
    public int MonedasActivas { get; set; }
    public int MetodosPagoActivos { get; set; }
    public int UsuariosActivos { get; set; }

    public int VentasCantidadMes { get; set; }
    public int ComprasCantidadMes { get; set; }
    public decimal VentasHnlMes { get; set; }
    public decimal ComprasHnlMes { get; set; }
    public decimal VentasHnlMesAnterior { get; set; }
    public decimal ComprasHnlMesAnterior { get; set; }
    public decimal? VariacionVentasPorcentaje { get; set; }
    public decimal? VariacionComprasPorcentaje { get; set; }
    public decimal BalanceNetoMesHnl { get; set; }
    public decimal TicketPromedioMesHnl { get; set; }

    public int VentasTotalesCantidad { get; set; }
    public decimal VentasTotalesHnl { get; set; }

    public int ComprasPendientesCantidad { get; set; }
    public decimal ComprasPendientesHnl { get; set; }

    public decimal ExistenciaSaludablePorcentaje { get; set; }
    public decimal ChartMaximoHnl { get; set; }

    public List<DashboardMesViewModel> Evolucion { get; set; } = [];
    public List<Producto> StockCritico { get; set; } = [];
    public List<Venta> VentasRecientes { get; set; } = [];
    public List<Compra> ComprasRecientes { get; set; } = [];
    public List<DashboardTopProductoViewModel> TopProductos { get; set; } = [];
    public List<DashboardDistribucionViewModel> VentasPorMetodoPago { get; set; } = [];
    public List<DashboardDistribucionViewModel> VentasPorSucursal { get; set; } = [];
}

public class DashboardMesViewModel
{
    public string Etiqueta { get; set; } = string.Empty;
    public decimal VentasHnl { get; set; }
    public decimal ComprasHnl { get; set; }
    public decimal BalanceHnl => VentasHnl - ComprasHnl;
    public int VentasAltura { get; set; }
    public int ComprasAltura { get; set; }
}

public class DashboardTopProductoViewModel
{
    public int ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int UnidadesVendidas { get; set; }
    public decimal IngresosHnl { get; set; }
    public int Porcentaje { get; set; }
}

public class DashboardDistribucionViewModel
{
    public string Etiqueta { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal MontoHnl { get; set; }
    public decimal Porcentaje { get; set; }
}
