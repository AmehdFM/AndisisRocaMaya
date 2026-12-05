using System.Globalization;
using System.Security;
using System.Text;
using SistemaRocaMaya.Assets;
using ChartColors = SistemaRocaMaya.Assets.RocaMayaTokens.Color.Chart;
using ChartPalette = SistemaRocaMaya.Assets.RocaMayaTokens.Color.Chart.Palette;

namespace SistemaRocaMaya.Services.Reports;

/*
Representa una serie numérica identificada para construir gráficos comparativos documentales.
Atributos:
- Name: Nombre identificador de serie gráfica.
- Values: Valores numéricos de serie gráfica.
Métodos:
Ninguno.
*/
public sealed record ReportChartSeries(string Name, IReadOnlyList<decimal> Values);

/*
Genera gráficos vectoriales paginados comparando series numéricas por categorías etiquetadas.
Atributos:
- Colors: Colores alternados para series gráficas.
- Title: Título visible del elemento documental.
- Labels: Etiquetas descriptivas de categorías gráficas.
- Series: Series numéricas comparadas mediante barras.
Métodos:
- RenderPages(): Genera gráficos paginando categorías disponibles.
- Render(int start, int count, ReportAppearance appearance): Dibuja barras vectoriales por categoría.
- Y(decimal value): Convierte importe en coordenada vertical.
- Number(double value): Formatea coordenadas usando cultura invariable.
- Escape(string value): Escapa texto para contenido vectorial.
*/
public sealed record ReportChart(string Title, IReadOnlyList<string> Labels, IReadOnlyList<ReportChartSeries> Series)
{
    private static readonly string[] Colors =
    [
        ChartPalette.Sky.Base, ChartPalette.Peach.Base, ChartPalette.Lavender.Base, ChartPalette.Mint.Base,
        ChartPalette.Vanilla.Base, ChartPalette.Rose.Base, ChartPalette.Steel.Base, ChartPalette.Sage.Base,
        ChartPalette.Coral.Base, ChartPalette.Turquoise.Base, ChartPalette.Sand.Base, ChartPalette.Slate.Base
    ];

    internal IReadOnlyList<string>? CategoryColors { get; init; }

    public IEnumerable<string> RenderPages() => RenderPages(ReportAppearance.Institutional);

    internal IEnumerable<string> RenderPages(ReportAppearance appearance)
    {
        if (Series.Count == 0 || Labels.Count == 0) yield break;
        for (var start = 0; start < Labels.Count; start += 12)
            yield return Render(start, Math.Min(12, Labels.Count - start), appearance);
    }

    /* Dibuja barras vectoriales por categoría. */
    private string Render(int start, int count, ReportAppearance appearance)
    {
        var values = Series.SelectMany(series => series.Values.Skip(start).Take(count)).ToArray();
        var minimum = Math.Min(0m, values.Min());
        var maximum = Math.Max(0m, values.Max());
        if (maximum == minimum) maximum = minimum + 1m;
        /* Convierte importe en coordenada vertical. */
        double Y(decimal value) => 68 + (double)((maximum - value) / (maximum - minimum)) * 122;
        /* Formatea coordenadas usando cultura invariable. */
        static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
        /* Escapa texto para contenido vectorial. */
        static string Escape(string value) => SecurityElement.Escape(value) ?? "";
        const int right = 712;
        var ticks = Enumerable.Range(0, 5).Select(tick => minimum + (maximum - minimum) * tick / 4).ToArray();
        var left = Math.Max(80, ticks.Max(amount => ReportDocument.FormatMoney(amount).Length) * 7 + 10);
        var labelColor = appearance.Shade(ChartColors.Structure.Label);
        var font = Escape(ReportDocument.DocumentFont);
        var labelSize = RocaMayaTokens.Report.Typography.ChartLabel.SizePt;
        var svg = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 720 240\" font-family=\"{font}\" font-size=\"{labelSize}\" fill=\"{labelColor}\">");
        svg.Append($"<text x=\"0\" y=\"16\" font-size=\"{RocaMayaTokens.Report.Typography.Section.SizePt}\" fill=\"{appearance.Shade(ChartColors.Structure.Title)}\">{Escape(Title)}</text>");
        if (CategoryColors is null || Series.Count != 1)
        {
            for (var index = 0; index < Series.Count; index++)
            {
                var x = index * 210;
                var color = appearance.Shade(Colors[index % Colors.Length]);
                svg.Append($"<rect x=\"{x}\" y=\"29\" width=\"9\" height=\"9\" fill=\"{color}\"/><text x=\"{x + 14}\" y=\"37\">{Escape(Series[index].Name)}</text>");
            }
        }
        foreach (var amount in ticks)
        {
            var y = Number(Y(amount));
            var grid = appearance.Shade(ChartColors.Structure.GridLine);
            svg.Append($"<path d=\"M {left},{y} H {right}\" fill=\"none\" stroke=\"{grid}\"/><text x=\"{left - 6}\" y=\"{Number(Y(amount) + 3)}\" text-anchor=\"end\">{Escape(ReportDocument.FormatMoney(amount))}</text>");
        }
        var categoryWidth = (right - left) / (double)count;
        var barWidth = Math.Min(24, categoryWidth / (Series.Count + 1));
        for (var category = 0; category < count; category++)
        {
            var center = left + categoryWidth * (category + 0.5);
            svg.Append($"<text x=\"{Number(center)}\" y=\"210\" text-anchor=\"middle\">{Escape(Labels[start + category])}</text>");
            for (var series = 0; series < Series.Count; series++)
            {
                var y = Y(Series[series].Values[start + category]);
                var zero = Y(0);
                var x = center - barWidth * Series.Count / 2 + series * barWidth;
                var fill = appearance.Shade(CategoryColors?[start + category] ?? Colors[series % Colors.Length]);
                var outline = appearance.Shade(ChartColors.Structure.ReferenceLine);
                svg.Append($"<rect x=\"{Number(x)}\" y=\"{Number(Math.Min(y, zero))}\" width=\"{Number(Math.Max(barWidth - 2, 1))}\" height=\"{Number(Math.Abs(y - zero))}\" fill=\"{fill}\" stroke=\"{outline}\" stroke-width=\"{RocaMayaTokens.Chart.BarOutline}\"/>");
            }
        }
        svg.Append($"<path d=\"M {left},68 V 190 M {left},{Number(Y(0))} H {right}\" fill=\"none\" stroke=\"{appearance.Shade(ChartColors.Structure.Axis)}\"/></svg>");
        return svg.ToString();
    }
}
