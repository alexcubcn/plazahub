using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ParkingHub.Infrastructure.Pdf;

public class ReciboAlquilerData
{
    public required string NombreParking { get; init; }
    public required string NumeroPlaza { get; init; }
    public required string NombreInquilino { get; init; }
    public required string Periodo { get; init; }
    public required decimal Monto { get; init; }
    public required string Metodo { get; init; }
    public required string Estado { get; init; }
    public required DateTime? FechaPago { get; init; }
    public required Guid PagoId { get; init; }
}

public class ReciboAlquilerDocument(ReciboAlquilerData data) : IDocument
{
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().AlignCenter().Text(x =>
            {
                x.Span("ParkingHub · Recibo generado automáticamente").FontSize(8).FontColor(Colors.Grey.Medium);
            });
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text("RECIBO DE ALQUILER").Bold().FontSize(18);
                col.Item().Text(data.NombreParking).FontSize(13).FontColor(Colors.Grey.Darken2);
            });
            row.ConstantItem(120).AlignRight().Column(col =>
            {
                col.Item().Text("Referencia").Bold().FontSize(9).FontColor(Colors.Grey.Medium);
                col.Item().Text(data.PagoId.ToString("N")[..12].ToUpperInvariant()).FontSize(9).FontColor(Colors.Grey.Darken1);
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.Column(col =>
        {
            col.Spacing(16);

            col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn();
                    cols.RelativeColumn();
                });

                AddRow(table, "Inquilino", data.NombreInquilino);
                AddRow(table, "Plaza", data.NumeroPlaza);
                AddRow(table, "Período", data.Periodo);
                AddRow(table, "Importe", $"{data.Monto:N2} €");
                AddRow(table, "Método de pago", FormatMetodo(data.Metodo));
                AddRow(table, "Estado", data.Estado);
                AddRow(table, "Fecha de pago", data.FechaPago.HasValue
                    ? data.FechaPago.Value.ToString("dd/MM/yyyy HH:mm") + " UTC"
                    : "—");
            });

            col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

            col.Item().AlignRight().Text(x =>
            {
                x.Span("Total: ").Bold().FontSize(14);
                x.Span($"{data.Monto:N2} €").Bold().FontSize(14).FontColor(Colors.Green.Darken2);
            });
        });
    }

    private static void AddRow(TableDescriptor table, string label, string value)
    {
        table.Cell().PaddingVertical(4).Text(label).Bold().FontColor(Colors.Grey.Darken2);
        table.Cell().PaddingVertical(4).Text(value);
    }

    private static string FormatMetodo(string metodo) => metodo switch
    {
        "EFECTIVO" => "Efectivo",
        "BIZUM_PROPIETARIO" => "Bizum (al propietario)",
        "BIZUM_PARKING" => "Bizum (al parking)",
        _ => metodo
    };
}
