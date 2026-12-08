using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Assets;
using Report = SistemaRocaMaya.Assets.RocaMayaTokens.Report;

namespace SistemaRocaMaya.Services.Reports;

/// <summary>Inserta en los informes los mismos gráficos que muestran las pantallas.</summary>
internal static class ReportCharts
{
    public static void Compose(IContainer container, ReportAppearance appearance, ReportChart chart, double widthMm, double heightMm, double textScale = 1)
    {
        var png = ChartPlotter.RenderPng(plot => ChartPlotter.Draw(plot, chart, appearance.Shade), widthMm, heightMm, textScale);
        Block(container, appearance, chart.Title, chart.Subtitle, png);
    }

    public static void ComposeLine(IContainer container, ReportAppearance appearance, string title, ReportLine line,
        double widthMm, double heightMm, double textScale = 1) =>
        Block(container, appearance, title, null,
            ChartPlotter.RenderPng(plot => ChartPlotter.Draw(plot, line, appearance.Shade), widthMm, heightMm, textScale));

    private static void Block(IContainer container, ReportAppearance appearance, string title, string? subtitle, byte[] png) =>
        container.ShowEntire().Column(block =>
        {
            block.Spacing(1, Unit.Millimetre);
            block.Item().Text(title).FontSize(Report.Typography.Body.SizePt).SemiBold().FontColor(appearance.Heading);
            if (subtitle is { Length: > 0 })
                block.Item().Text(subtitle).FontSize(Report.Typography.Metadata.SizePt)
                    .FontColor(appearance.Shade(RocaMayaTokens.Color.Text.Muted));
            block.Item().Image(png).FitWidth();
        });
}
