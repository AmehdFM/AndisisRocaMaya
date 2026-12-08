using ScottPlot;
using SistemaRocaMaya.Assets;
using ChartColors = SistemaRocaMaya.Assets.RocaMayaTokens.Color.Chart;
using ChartPalette = SistemaRocaMaya.Assets.RocaMayaTokens.Color.Chart.Palette;

namespace SistemaRocaMaya.Services.Reports;

/*
Dibuja los gráficos con ScottPlot; las pantallas y los informes usan este mismo código para verse iguales.
Atributos:
- SeriesColors: Colores de las series en orden.
Métodos:
- Draw(Plot, ReportChart, shade): Dibuja barras agrupadas.
- Draw(Plot, ReportLine, shade): Dibuja una línea mensual con su referencia.
- RenderPng(draw, widthMm, heightMm, shade): Genera la imagen que se inserta en el PDF.
*/
public static class ChartPlotter
{
    // Barras en pastel (Base) con contorno Strong; las líneas usan Strong, según el sistema de diseño.
    public static readonly string[] BarColors = [ChartPalette.Sky.Base, ChartPalette.Peach.Base, ChartPalette.Mint.Base];
    public static readonly string[] BarOutlines = [ChartPalette.Sky.Strong, ChartPalette.Peach.Strong, ChartPalette.Mint.Strong];
    public static readonly string LineColor = ChartPalette.Sky.Strong;

    private const double PixelsPerMillimetre = 96d / 25.4d;
    private const int ImageScale = 3;

    public static void Draw(Plot plot, ReportChart chart, Func<string, string>? shade = null)
    {
        Reset(plot);
        var count = chart.Labels.Count;
        var positions = Enumerable.Range(0, count).Select(index => (double)(chart.Horizontal ? count - 1 - index : index)).ToArray();
        var width = 0.8 / Math.Max(1, chart.Series.Count);
        for (var index = 0; index < chart.Series.Count; index++)
        {
            var series = chart.Series[index];
            var offset = width * (index - (chart.Series.Count - 1) / 2d);
            var bars = plot.Add.Bars(positions.Select(value => value + offset).ToArray(),
                series.Values.Select(value => (double)value).ToArray());
            bars.Color = Color(BarColors[index % BarColors.Length], shade);
            bars.LegendText = series.Name;
            bars.Horizontal = chart.Horizontal;
            for (var bar = 0; bar < bars.Bars.Count; bar++)
            {
                bars.Bars[bar].Size = width * 0.9;
                bars.Bars[bar].LineColor = Color(chart.CategoryColors is not null ? ChartColors.Structure.ReferenceLine : BarOutlines[index % BarOutlines.Length], shade);
                bars.Bars[bar].LineWidth = RocaMayaTokens.Chart.BarOutline;
                if (chart.CategoryColors is not null && chart.Series.Count == 1 && bar < chart.CategoryColors.Count)
                    bars.Bars[bar].FillColor = Color(chart.CategoryColors[bar], shade);
                if (chart.ValueLabels is not null && chart.Series.Count == 1 && bar < chart.ValueLabels.Count)
                    bars.Bars[bar].Label = chart.ValueLabels[bar];
            }
        }
        if (chart.Series.Count > 1) plot.ShowLegend(Edge.Top);
        else plot.Legend.IsVisible = false;
        var all = chart.Series.SelectMany(series => series.Values).Select(value => (double)value).ToArray();
        if (chart.Horizontal)
        {
            var top = all.Append(0).Max();
            var low = all.Append(0).Min();
            var room = Math.Max((top - low) * (chart.ValueLabels is null ? 0.1 : 0.6), 0.1);
            var leftRoom = Math.Max((top - low) * (chart.ValueLabels is null ? 0.1 : 0.3), 0.1);
            plot.Axes.SetLimits(low < 0 ? low - leftRoom : 0, top + room, -0.55, Math.Max(0.55, count - 0.45));
            plot.Axes.Left.SetTicks(positions, chart.Labels.Select(label => Wrap(label, 22)).ToArray());
            plot.XLabel(chart.Unit);
        }
        else
        {
            SetLimits(plot, all, positions.Length, chart.ValueLabels is not null);
            plot.Axes.Bottom.SetTicks(positions, chart.Labels.Select(label => Wrap(label)).ToArray());
            plot.YLabel(chart.Unit);
        }
        Style(plot, shade);
    }

    public static void Draw(Plot plot, ReportLine line, Func<string, string>? shade = null)
    {
        Reset(plot);
        var positions = Enumerable.Range(0, line.Labels.Count).Select(index => (double)index).ToArray();
        var values = line.Values.Select(value => value is decimal number ? (double)number : double.NaN).ToArray();
        var available = values.Where(double.IsFinite).ToList();
        if (available.Count > 0)
        {
            var scatter = plot.Add.Scatter(positions, values);
            scatter.Color = Color(LineColor, shade);
            scatter.LineWidth = RocaMayaTokens.Chart.LineThickness;
            scatter.MarkerSize = RocaMayaTokens.Chart.MarkerSize;
            scatter.LegendText = ReportLine.SeriesText;
        }
        if (line.Reference is decimal threshold)
        {
            var reference = plot.Add.HorizontalLine((double)threshold);
            reference.Color = Color(ChartColors.Structure.ReferenceLine, shade);
            reference.LinePattern = LinePattern.Dashed;
            reference.LegendText = line.ReferenceText ?? "";
            available.Add((double)threshold);
        }
        if (available.Count > 0) plot.ShowLegend(Edge.Top);
        SetLimits(plot, available, positions.Length, false);
        plot.Axes.Bottom.SetTicks(positions, line.Labels.ToArray());
        plot.YLabel(line.Unit);
        Style(plot, shade);
    }

    /// <summary>Genera el PNG del gráfico al tamaño (en milímetros) que ocupará en la página.</summary>
    public static byte[] RenderPng(Action<Plot> draw, double widthMm, double heightMm, double textScale = 1)
    {
        var plot = new Plot { ScaleFactor = ImageScale * textScale };
        draw(plot);
        return plot.GetImageBytes((int)(widthMm * PixelsPerMillimetre * ImageScale),
            (int)(heightMm * PixelsPerMillimetre * ImageScale), ImageFormat.Png);
    }

    // Divide nombres largos en dos líneas para que no se encimen bajo las barras.
    private static string Wrap(string label, int limit = 12)
    {
        if (label.Length <= limit) return label;
        var split = label.LastIndexOf(' ', Math.Min(limit, label.Length - 1));
        if (split <= 0) return label[..(limit - 1)] + "…";
        var second = label[(split + 1)..];
        return label[..split] + '\n' + (second.Length <= limit ? second : second[..(limit - 1)] + "…");
    }

    private static void Reset(Plot plot)
    {
        plot.Clear();
        foreach (var panel in plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToArray())
            plot.Axes.Remove(panel);
    }

    private static void Style(Plot plot, Func<string, string>? shade)
    {
        plot.FigureBackground.Color = Color(ChartColors.Structure.Surface, shade);
        plot.DataBackground.Color = Color(ChartColors.Structure.Surface, shade);
        plot.Axes.Color(Color(ChartColors.Structure.Label, shade));
        plot.Grid.MajorLineColor = Color(ChartColors.Structure.GridLine, shade);
    }

    private static ScottPlot.Color Color(string hex, Func<string, string>? shade) => ScottPlot.Color.FromHex(shade?.Invoke(hex) ?? hex);

    private static void SetLimits(Plot plot, IEnumerable<double> values, int count, bool roomForLabels)
    {
        var available = values.Append(0).ToArray();
        var minimum = available.Min();
        var maximum = available.Max();
        var padding = Math.Max((maximum - minimum) * (roomForLabels ? 0.2 : 0.1), 0.1);
        plot.Axes.SetLimits(-0.55, Math.Max(0.55, count - 0.45), minimum < 0 ? minimum - padding : 0, maximum + padding);
    }
}
