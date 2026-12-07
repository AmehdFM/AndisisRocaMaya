using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ScottPlot.WPF;
using SistemaRocaMaya.Assets;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class AccountingView : UserControl
{
    private static readonly string[] SeriesColors =
    [
        RocaMayaTokens.Color.Chart.Palette.Sky.Strong,
        RocaMayaTokens.Color.Chart.Palette.Peach.Strong,
        RocaMayaTokens.Color.Chart.Palette.Mint.Strong
    ];

    public AccountingView()
    {
        InitializeComponent();
        Unloaded += (_, _) => (DataContext as AccountingViewModel)?.CancelPendingFilterRefresh();
    }

    private async void EnsureYearSelected(object sender, RoutedEventArgs e)
    {
        if (sender is not ComboBox { SelectedItem: null } selector || !ReferenceEquals(e.Source, selector)) return;
        await selector.Dispatcher.InvokeAsync(() =>
        {
            var currentYear = DateTime.Today.Year;
            if (selector.IsLoaded && selector.SelectedItem is null && selector.Items.Contains(currentYear))
                selector.SetCurrentValue(ComboBox.SelectedItemProperty, currentYear);
        }, DispatcherPriority.Loaded);
    }

    private void LedgerAccount_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox { IsVisible: true, SelectedItem: CuentaContable account } &&
            DataContext is AccountingViewModel { SelectedSection: "Libro mayor", IsBusy: false } viewModel)
            viewModel.SelectedAccount = account;
    }

    private void Statement_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (sender is not ScrollViewer { ScrollableHeight: > 0 } viewer ||
            Keyboard.Modifiers.HasFlag(ModifierKeys.Control)) return;

        var lines = SystemParameters.WheelScrollLines;
        var distance = lines < 0 ? viewer.ViewportHeight : lines * 16;
        viewer.ScrollToVerticalOffset(viewer.VerticalOffset - distance * e.Delta / 120d);
        e.Handled = true;
    }

    private void Plot_Loaded(object sender, RoutedEventArgs e) => DrawPlot((WpfPlot)sender);

    private void Plot_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is WpfPlot { IsLoaded: true } plot) DrawPlot(plot);
    }

    private static void DrawPlot(WpfPlot control)
    {
        var plot = control.Plot;
        plot.Clear();
        foreach (var panel in plot.Axes.GetPanels().OfType<ScottPlot.Panels.LegendPanel>().ToArray())
            plot.Axes.Remove(panel);

        if (control.DataContext is AccountingIndicatorViewModel indicator)
            DrawIndicator(plot, indicator);
        else if (control.DataContext is ReportChart chart)
            DrawBars(plot, chart);

        plot.FigureBackground.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Surface);
        plot.DataBackground.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Surface);
        plot.Axes.Color(ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.Label));
        plot.Grid.MajorLineColor = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.GridLine);
        control.UserInputProcessor.Disable();
        control.Refresh();
    }

    private static void DrawIndicator(ScottPlot.Plot plot, AccountingIndicatorViewModel indicator)
    {
        var positions = Enumerable.Range(0, indicator.Months.Count).Select(index => (double)index).ToArray();
        var values = indicator.Months.Select(month => month.Valor is decimal value ? (double)value : double.NaN).ToArray();
        var available = values.Where(double.IsFinite).ToList();
        if (available.Count > 0)
        {
            var line = plot.Add.Scatter(positions, values);
            line.Color = ScottPlot.Color.FromHex(SeriesColors[0]);
            line.LineWidth = RocaMayaTokens.Chart.LineThickness;
            line.MarkerSize = RocaMayaTokens.Chart.MarkerSize;
            line.LegendText = "Histórico mensual y consulta";
        }
        if (indicator.Threshold is decimal threshold)
        {
            var reference = plot.Add.HorizontalLine((double)threshold);
            reference.Color = ScottPlot.Color.FromHex(RocaMayaTokens.Color.Chart.Structure.ReferenceLine);
            reference.LinePattern = ScottPlot.LinePattern.Dashed;
            reference.LegendText = indicator.Ideal;
            available.Add((double)threshold);
        }
        if (available.Count > 0) plot.ShowLegend(ScottPlot.Edge.Top);
        SetLimits(plot, available, positions.Length);
        plot.Axes.Bottom.SetTicks(positions, indicator.Months.Select(month => month.Label).ToArray());
        plot.YLabel(indicator.Unidad);
    }

    private static void DrawBars(ScottPlot.Plot plot, ReportChart chart)
    {
        var positions = Enumerable.Range(0, chart.Labels.Count).Select(index => (double)index).ToArray();
        var width = 0.8 / chart.Series.Count;
        for (var index = 0; index < chart.Series.Count; index++)
        {
            var series = chart.Series[index];
            var offset = width * (index - (chart.Series.Count - 1) / 2d);
            var positionsForSeries = positions.Select(value => value + offset).ToArray();
            var bars = plot.Add.Bars(positionsForSeries, series.Values.Select(value => (double)value).ToArray());
            bars.Color = ScottPlot.Color.FromHex(SeriesColors[index % SeriesColors.Length]);
            bars.LegendText = series.Name;
            foreach (var bar in bars.Bars) bar.Size = width * 0.9;
        }
        if (chart.Series.Count > 1) plot.ShowLegend(ScottPlot.Edge.Top);
        SetLimits(plot, chart.Series.SelectMany(series => series.Values).Select(value => (double)value), positions.Length);
        plot.Axes.Bottom.SetTicks(positions, chart.Labels.ToArray());
        plot.YLabel("Lempiras");
    }

    private static void SetLimits(ScottPlot.Plot plot, IEnumerable<double> values, int count)
    {
        var available = values.Append(0).ToArray();
        var minimum = available.Min();
        var maximum = available.Max();
        var padding = Math.Max((maximum - minimum) * 0.1, 0.1);
        plot.Axes.SetLimits(-0.55, Math.Max(0.55, count - 0.45), minimum - padding, maximum + padding);
    }
}
