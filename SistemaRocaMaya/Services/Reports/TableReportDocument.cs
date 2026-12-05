using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Report = SistemaRocaMaya.Assets.RocaMayaTokens.Report;

namespace SistemaRocaMaya.Services.Reports;

public sealed record ReportColumn(string Title, float Width = 1, bool Numeric = false);
public sealed record ReportRow(IReadOnlyList<string> Cells, bool IsTotal = false);

/// <summary>Compone la tabla, los totales y el gráfico opcional de una consulta.</summary>
public class TableReportDocument(ReportIssuer issuer, string title, string period,
    IReadOnlyList<ReportColumn> columns, IReadOnlyList<ReportRow> rows,
    bool landscape = false, IReadOnlyList<string>? notes = null, ReportChart? chart = null)
    : ReportDocument(issuer, title, period, landscape)
{
    public TableReportDocument(string companyName, string title, string period,
        IReadOnlyList<ReportColumn> columns, IReadOnlyList<ReportRow> rows,
        bool landscape = false, IReadOnlyList<string>? notes = null, ReportChart? chart = null)
        : this(new ReportIssuer(companyName), title, period, columns, rows, landscape, notes, chart) { }

    protected override int? RecordCount => rows.Count(row => !row.IsTotal);

    protected override void ComposeContent(IContainer container, ReportAppearance appearance)
    {
        var compact = columns.Count > 6;
        var rowHeight = compact ? Report.Table.Compact.RowMinMm : Report.Table.Normal.RowMinMm;
        var headerHeight = compact ? Report.Table.Compact.HeaderMinMm : Report.Table.Normal.HeaderMinMm;
        var padding = compact ? Report.Table.Compact.HorizontalPaddingMm : Report.Table.Normal.HorizontalPaddingMm;
        var verticalPadding = compact ? (float)Report.Table.Compact.VerticalPaddingMm : Report.Table.Normal.VerticalPaddingMm;

        var tailStart = rows.Count;
        while (tailStart > 0 && rows[tailStart - 1].IsTotal)
            tailStart--;
        if (tailStart > 0 && (tailStart < rows.Count || notes is { Count: > 0 }))
            tailStart--;

        container.Column(column =>
        {
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(DefineColumns);
                table.Header(header =>
                {
                    foreach (var reportColumn in columns)
                    {
                        var cell = header.Cell().Background(appearance.TableHeader)
                            .MinHeight(headerHeight, Unit.Millimetre)
                            .PaddingHorizontal(padding, Unit.Millimetre)
                            .PaddingVertical(verticalPadding, Unit.Millimetre).AlignMiddle();
                        if (reportColumn.Numeric) cell = cell.AlignRight();
                        cell.Text(reportColumn.Title).FontSize(Report.Typography.TableHeader.SizePt)
                            .FontColor(appearance.TableHeaderText).SemiBold();
                    }
                });
                ComposeRows(table, 0, tailStart);
                if (tailStart < rows.Count)
                {
                    table.Cell().ColumnSpan((uint)columns.Count).PreventPageBreak().Column(tail =>
                    {
                        tail.Item().Table(details =>
                        {
                            details.ColumnsDefinition(DefineColumns);
                            ComposeRows(details, tailStart, rows.Count);
                        });
                        if (notes is { Count: > 0 })
                            tail.Item().Element(ComposeNotes);
                    });
                }
            });

            if (rows.Count == 0)
            {
                column.Item().PaddingTop(Report.SectionGapMm, Unit.Millimetre)
                    .Text("Sin registros para los criterios seleccionados.");
                if (notes is { Count: > 0 })
                    column.Item().Element(ComposeNotes);
            }

            if (chart is not null)
                foreach (var svg in chart.RenderPages(appearance))
                    column.Item().PaddingTop(Report.SectionGapMm, Unit.Millimetre).ShowEntire()
                        .AlignCenter().MaxWidth(Report.ChartSizesMm.Main[0], Unit.Millimetre)
                        .Svg(svg).FitWidth();
        });

        void DefineColumns(TableColumnsDefinitionDescriptor definition)
        {
            foreach (var reportColumn in columns)
                definition.RelativeColumn(reportColumn.Width);
        }

        void ComposeRows(TableDescriptor table, int start, int end)
        {
            for (var rowIndex = start; rowIndex < end; rowIndex++)
            {
                var row = rows[rowIndex];
                var background = row.IsTotal ? appearance.Total
                    : rowIndex % 2 == 0 ? appearance.Paper : appearance.AlternateRow;
                for (var index = 0; index < columns.Count; index++)
                {
                    var cell = table.Cell().PreventPageBreak().Background(background)
                        .MinHeight(rowHeight, Unit.Millimetre)
                        .BorderBottom((float)Report.Table.DividerPt).BorderColor(appearance.Divider)
                        .PaddingHorizontal(padding, Unit.Millimetre)
                        .PaddingVertical(verticalPadding, Unit.Millimetre).AlignMiddle();
                    if (columns[index].Numeric)
                        cell = cell.AlignRight().DefaultTextStyle(style => style.EnableFontFeature("tnum"));
                    var text = cell.Text(row.Cells[index]).FontSize(compact
                        ? Report.Typography.DenseTableCell.SizePt : Report.Typography.TableCell.SizePt);
                    if (row.IsTotal) text.Bold();
                }
            }
        }

        void ComposeNotes(IContainer box)
        {
            box.Background(appearance.Total).PaddingVertical(2, Unit.Millimetre)
                .PaddingHorizontal(Report.SectionGapMm, Unit.Millimetre)
                .Column(summary =>
                {
                    foreach (var note in notes ?? [])
                        summary.Item().Text(note).FontSize(Report.Typography.Subtotal.SizePt).SemiBold();
                });
        }
    }
}
