using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Services.Reports;

/*
Define encabezado, ancho relativo y alineación numérica de columnas documentales.
Atributos:
- Title: Título visible del elemento documental.
- Width: Ancho relativo de columna documental.
- Numeric: Indica alineación derecha del contenido.
Métodos:
Ninguno.
*/
public sealed record ReportColumn(string Title, float Width = 1, bool Numeric = false);
/*
Representa celdas textuales y distinción visual de totales en tablas.
Atributos:
- Cells: Textos correspondientes a celdas documentales.
- IsTotal: Indica fila destacada como total.
Métodos:
Ninguno.
*/
public sealed record ReportRow(IReadOnlyList<string> Cells, bool IsTotal = false);

/*
Compone documentos tabulares con columnas configurables, notas y gráficos opcionales.
Atributos:
- companyName: Nombre empresarial mostrado en documento.
- title: Título visible del elemento documental.
- period: Período consultado presentado en documento.
- columns: Definiciones visuales de columnas tabulares.
- rows: Filas textuales del reporte tabular.
- landscape: Indica orientación horizontal del documento.
- notes: Observaciones adicionales presentadas sobre tabla.
- chart: Gráfico comparativo opcional del documento.
Métodos:
- TableReportDocument(string companyName, string title, string period, IReadOnlyList<ReportColumn> columns, IReadOnlyList<ReportRow> rows, bool landscape = false, IReadOnlyList<string>? notes = null, ReportChart? chart = null): Inicializa tablas con gráficos opcionales.
- ComposeContent(IContainer container): Compone tablas, notas y gráficos.
*/
public class TableReportDocument(string companyName, string title, string period,
    IReadOnlyList<ReportColumn> columns, IReadOnlyList<ReportRow> rows,
    bool landscape = false, IReadOnlyList<string>? notes = null, ReportChart? chart = null)
    : ReportDocument(companyName, title, period, landscape)
{
    /* Compone tablas, notas y gráficos. */
    protected override void ComposeContent(IContainer container)
    {
        container.Column(column =>
        {
            foreach (var note in notes ?? [])
                column.Item().PaddingBottom(6).Text(note);

            column.Item().Table(table =>
            {
                table.ColumnsDefinition(definition =>
                {
                    foreach (var reportColumn in columns)
                        definition.RelativeColumn(reportColumn.Width);
                });
                table.Header(header =>
                {
                    foreach (var reportColumn in columns)
                    {
                        var cell = header.Cell().Background(PaleBlue).Padding(6);
                        if (reportColumn.Numeric) cell = cell.AlignRight();
                        cell.Text(reportColumn.Title).SemiBold();
                    }
                });
                foreach (var row in rows)
                {
                    for (var index = 0; index < columns.Count; index++)
                    {
                        var cell = table.Cell().Background(row.IsTotal ? PaleBlue : BrandPalette.Hex("White"))
                            .BorderBottom(0.5f).BorderColor(Divider).Padding(6);
                        if (columns[index].Numeric) cell = cell.AlignRight();
                        var text = cell.Text(row.Cells[index]);
                        if (row.IsTotal) text.SemiBold();
                    }
                }
            });

            if (rows.Count == 0)
                column.Item().PaddingTop(8).Text("Sin registros para los criterios seleccionados.");

            if (chart is not null)
                foreach (var svg in chart.RenderPages())
                    column.Item().PaddingTop(16).ShowEntire().Svg(svg).FitWidth();
        });
    }
}
