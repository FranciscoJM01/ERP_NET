using System.Globalization;
using ErpUnicah.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ErpUnicah.Services;

public class FacturaPdfDocument : IDocument
{
    private readonly Venta _venta;

    public FacturaPdfDocument(Venta venta)
    {
        _venta = venta;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public DocumentSettings GetSettings() => DocumentSettings.Default;

    public void Compose(IDocumentContainer container)
    {
        var cultura = CultureInfo.GetCultureInfo("es-HN");

        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(35);
            page.DefaultTextStyle(style => style.FontSize(10));

            page.Header().Column(column =>
            {
                column.Item().Text("ERP UNICAH").FontSize(20).Bold();
                column.Item().Text("FACTURA").FontSize(16).Bold();
                column.Item().Text($"Número: {_venta.NumeroFactura}");
                column.Item().Text($"Fecha: {_venta.Fecha:dd/MM/yyyy HH:mm}");
                column.Item().Text($"Sucursal: {_venta.Sucursal.Nombre}");
                column.Item().Text($"Dirección: {_venta.Sucursal.Direccion ?? "-"}");
                column.Item().Text($"Teléfono: {_venta.Sucursal.Telefono ?? "-"}");
                column.Item().Text($"Correo: {_venta.Sucursal.Correo ?? "-"}");
                column.Item().Text($"Método de pago: {_venta.MetodoPago.Nombre}");
                column.Item().Text($"Moneda: {_venta.Moneda.Codigo} - {_venta.Moneda.Nombre}");
                column.Item().Text($"Tipo de cambio: 1 {_venta.Moneda.Codigo} = {_venta.TipoCambio.ToString("N6", cultura)} HNL");
                column.Item().PaddingTop(8).Text($"Cliente: {_venta.Cliente.Nombre}").Bold();
                column.Item().Text($"Teléfono: {_venta.Cliente.Telefono ?? "-"}");
                column.Item().Text($"Correo: {_venta.Cliente.Correo ?? "-"}");
                column.Item().Text($"Dirección: {_venta.Cliente.Direccion ?? "-"}");
            });

            page.Content().PaddingVertical(20).Column(column =>
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(28);
                        columns.RelativeColumn(4);
                        columns.ConstantColumn(95);
                        columns.ConstantColumn(75);
                        columns.ConstantColumn(75);
                        columns.ConstantColumn(75);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCell).Text("Cant.").Bold();
                        header.Cell().Element(HeaderCell).Text("Producto").Bold();
                        header.Cell().Element(HeaderCell).Text("Impuesto").Bold();
                        header.Cell().Element(HeaderCell).AlignRight().Text("Precio").Bold();
                        header.Cell().Element(HeaderCell).AlignRight().Text("Impuesto").Bold();
                        header.Cell().Element(HeaderCell).AlignRight().Text("Total").Bold();
                    });

                    foreach (var detalle in _venta.Detalles)
                    {
                        var subtotalLinea = detalle.PrecioUnitario * detalle.Cantidad;
                        table.Cell().Element(BodyCell).Text(detalle.Cantidad.ToString(cultura));
                        table.Cell().Element(BodyCell).Text(detalle.NombreProducto);
                        var nombreImpuesto = detalle.ImpuestoNombre ?? (detalle.ProductoExento ? "Exento" : "Impuesto");
                        table.Cell().Element(BodyCell).Text(
                            $"{nombreImpuesto} ({(detalle.TasaImpuesto * 100).ToString("0.##", cultura)}%)");
                        table.Cell().Element(BodyCell).AlignRight().Text(Moneda(detalle.PrecioUnitario, cultura));
                        table.Cell().Element(BodyCell).AlignRight().Text(Moneda(detalle.Impuesto, cultura));
                        table.Cell().Element(BodyCell).AlignRight().Text(Moneda(subtotalLinea + detalle.Impuesto, cultura));
                    }
                });

                column.Item().PaddingTop(16).AlignRight().Column(totales =>
                {
                    totales.Item().Text($"Subtotal: {Moneda(_venta.Subtotal, cultura)}");
                    totales.Item().Text($"Impuestos: {Moneda(_venta.Impuesto, cultura)}");
                    totales.Item().Text($"Total: {Moneda(_venta.Total, cultura)}").FontSize(14).Bold();
                });
            });

            page.Footer().AlignCenter().Text($"Valores expresados en {_venta.Moneda.Nombre} ({_venta.Moneda.Codigo})");
        });
    }

    private string Moneda(decimal valor, CultureInfo cultura) =>
        $"{_venta.Moneda.Simbolo} {valor.ToString("N2", cultura)}";

    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten2).Padding(5);

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
}
