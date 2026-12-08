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

    private void Plot_Loaded(object sender, RoutedEventArgs e) => PlotHost.Loaded(sender, e);

    private void Plot_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e) => PlotHost.DataContextChanged(sender, e);
}
