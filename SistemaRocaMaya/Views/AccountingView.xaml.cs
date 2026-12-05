using System.Windows;
using System.Windows.Controls;
using ScottPlot.WPF;
using SistemaRocaMaya.Assets;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Presenta indicadores contables mensuales mediante gráficos para analizar resultados financieros.
Atributos:
Ninguno.
Métodos:
- AccountingView: Inicializa componentes visuales de contabilidad.
- IndicatorPlot_Loaded: Dibuja indicadores cuando cargan gráficos.
- IndicatorPlot_DataContextChanged: Redibuja gráficos ante cambios contextuales.
- DrawIndicator: Traza valores mensuales y umbrales.
*/
public partial class AccountingView : UserControl
{
    /* Inicializa componentes visuales de contabilidad. */
    public AccountingView()
    {
        InitializeComponent();
    }

    /* Dibuja indicadores cuando cargan gráficos. */
    private void IndicatorPlot_Loaded(object sender, RoutedEventArgs e) => DrawIndicator((WpfPlot)sender);

    /* Redibuja gráficos ante cambios contextuales. */
    private void IndicatorPlot_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is WpfPlot plot && plot.IsLoaded) DrawIndicator(plot);
    }

    /* Traza valores mensuales y umbrales. */
    private static void DrawIndicator(WpfPlot control)
    {
        var plot = control.Plot;
        plot.Clear();
        foreach (var panel in plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToArray())
            plot.Axes.Remove(panel);
        if (control.DataContext is not AccountingIndicatorViewModel indicator)
        {
            control.Refresh();
            return;
        }

        var positions = Enumerable.Range(0, indicator.Months.Count).Select(index => (double)index).ToArray();
        var values = indicator.Months.Select(month => month.Valor is decimal value ? (double)value : double.NaN).ToArray();
        var available = values.Where(double.IsFinite).ToList();
        if (available.Count > 0)
        {
            var line = plot.Add.Scatter(positions, values);
            line.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Palette.Sky.Strong);
            line.LineWidth = RocaMayaTokens.Chart.LineThickness;
            line.MarkerSize = RocaMayaTokens.Chart.MarkerSize;
            if (indicator.Threshold is decimal threshold)
            {
                var reference = plot.Add.HorizontalLine((double)threshold);
                reference.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.ReferenceLine);
                reference.LinePattern = ScottPlot.LinePattern.Dashed;
                line.LegendText = "Serie mensual";
                reference.LegendText = "Umbral";
                var legend = plot.ShowLegend(ScottPlot.Edge.Top);
                legend.Padding = new ScottPlot.PixelPadding(RocaMayaTokens.Spacing.XS, RocaMayaTokens.Spacing.XS);
                available.Add((double)threshold);
            }
        }

        var minimum = available.Count == 0 ? 0 : Math.Min(0, available.Min());
        var maximum = available.Count == 0 ? 1 : Math.Max(0, available.Max());
        var padding = Math.Max((maximum - minimum) * 0.1, 0.1);
        plot.Axes.SetLimits(-0.3, Math.Max(0.7, positions.Length - 0.7), minimum - padding, maximum + padding);
        plot.Axes.Bottom.SetTicks(positions, indicator.Months.Select(month => month.Label).ToArray());
        plot.YLabel(indicator.Unidad);
        plot.FigureBackground.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Surface);
        plot.DataBackground.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Surface);
        plot.Axes.Color(ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Label));
        plot.Grid.MajorLineColor = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.GridLine);
        control.UserInputProcessor.Disable();
        control.Refresh();
    }
}
