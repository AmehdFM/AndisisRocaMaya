using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/* Carga las facturas al seleccionar una apertura de caja. */
public partial class SalesView : UserControl
{
    public SalesView() => InitializeComponent();

    private void DetailLayout_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!e.WidthChanged) return;

        var compact = e.NewSize.Width < 950;
        SessionColumn.Width = new GridLength(compact ? 0 : 208);
        SessionGap.Width = new GridLength(compact ? 0 : 12);
        Grid.SetColumn(SessionPanel, compact ? 2 : 0);
        Grid.SetRowSpan(SessionPanel, compact ? 1 : 2);
        SessionsList.MaxHeight = compact ? 116 : double.PositiveInfinity;
        SessionPanel.Margin = compact ? new Thickness(0, 0, 0, 10) : new Thickness();
    }

    private async void Session_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource == SessionsList
            && DataContext is SalesViewModel { IsManager: true, IsBusy: false, SelectedSession: not null } viewModel)
            await viewModel.LoadSessionSalesAsync();
    }
}
