using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Assets;
using Report = SistemaRocaMaya.Assets.RocaMayaTokens.Report;

namespace SistemaRocaMaya.Services.Reports;

public sealed record ReportCard(string Label, string Value, string? Caption = null);

/// <summary>Base de los informes sintetizados: una sola página, tres cifras clave, texto y pocos gráficos.</summary>
public abstract class SummaryReportDocument(ReportIssuer issuer, string title, string period, bool landscape = false)
    : ReportDocument(issuer, title, period, landscape)
{
    protected static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-HN");

    protected sealed override void ComposeContent(IContainer container, ReportAppearance appearance) =>
        container.ScaleToFit().Column(column =>
        {
            column.Spacing(Report.SectionGapMm, Unit.Millimetre);
            ComposeSummary(column, appearance);
        });

    protected abstract void ComposeSummary(ColumnDescriptor column, ReportAppearance appearance);

    /// <summary>Tres cifras clave en tarjetas sobrias, todas del mismo color.</summary>
    protected static void Cards(ColumnDescriptor column, ReportAppearance appearance, IReadOnlyList<ReportCard> cards) =>
        column.Item().Row(row =>
        {
            row.Spacing(Report.SectionGapMm / 2f, Unit.Millimetre);
            foreach (var card in cards)
                row.RelativeItem().Background(appearance.Total).Padding(2.5f, Unit.Millimetre).Column(content =>
                {
                    content.Item().Text(card.Label).FontSize(Report.Typography.Metadata.SizePt)
                        .FontColor(appearance.Shade(RocaMayaTokens.Color.Text.Muted));
                    content.Item().Text(card.Value).FontSize(Report.Typography.Subsection.SizePt).Bold().FontColor(appearance.Heading);
                    if (card.Caption is { Length: > 0 })
                        content.Item().Text(card.Caption).FontSize(Report.Typography.Metadata.SizePt)
                            .FontColor(appearance.Shade(RocaMayaTokens.Color.Text.Secondary));
                });
        });

    /// <summary>Sección de texto corrido, como en un informe normal.</summary>
    protected static void Section(ColumnDescriptor column, ReportAppearance appearance, string title, IEnumerable<string> paragraphs) =>
        column.Item().Column(block =>
        {
            block.Spacing(1.5f, Unit.Millimetre);
            block.Item().Text(title).FontSize(Report.Typography.Section.SizePt).SemiBold().FontColor(appearance.Heading);
            foreach (var paragraph in paragraphs)
                block.Item().Text(paragraph).FontSize(Report.Typography.Body.SizePt).LineHeight(1.3f);
        });

    /// <summary>Uno o dos gráficos pequeños, uno junto al otro.</summary>
    protected static void Charts(ColumnDescriptor column, params Action<IContainer>?[] charts)
    {
        var shown = charts.OfType<Action<IContainer>>().ToArray();
        for (var start = 0; start < shown.Length; start += 2)
        {
            var pair = shown.Skip(start).Take(2).ToArray();
            column.Item().Row(row =>
            {
                row.Spacing(Report.SectionGapMm, Unit.Millimetre);
                foreach (var chart in pair) row.RelativeItem().Element(chart);
                if (pair.Length == 1) row.RelativeItem();
            });
        }
    }

    protected static Action<IContainer>? Chart(ReportAppearance appearance, ReportChart? chart, double widthMm = 88, double heightMm = 46) =>
        chart is null ? null : box => ReportCharts.Compose(box, appearance, chart, widthMm, heightMm, 0.8);

    protected static Action<IContainer> Line(ReportAppearance appearance, string title, ReportLine line, double widthMm = 88, double heightMm = 46) =>
        box => ReportCharts.ComposeLine(box, appearance, title, line, widthMm, heightMm, 0.8);
}
