using System.Windows;
using ScottPlot.WPF;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/// <summary>Dibuja en pantalla los gráficos con el mismo código que usan los informes.</summary>
internal static class PlotHost
{
    public static void Draw(WpfPlot control)
    {
        switch (control.DataContext)
        {
            case AccountingIndicatorViewModel indicator: ChartPlotter.Draw(control.Plot, indicator.ToLine()); break;
            case ReportChart chart: ChartPlotter.Draw(control.Plot, chart); break;
            default: control.Plot.Clear(); break;
        }
        control.UserInputProcessor.Disable();
        control.Refresh();
    }

    public static void Loaded(object sender, RoutedEventArgs e) => Draw((WpfPlot)sender);

    public static void DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is WpfPlot { IsLoaded: true } plot) Draw(plot);
    }
}
