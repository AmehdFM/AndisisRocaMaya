using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/* Carga las facturas al seleccionar una apertura de caja. */
public partial class SalesView : UserControl
{
    public SalesView() => InitializeComponent();

    private async void Session_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource == SessionsList
            && DataContext is SalesViewModel { IsManager: true, IsBusy: false, SelectedSession: not null } viewModel)
            await viewModel.LoadSessionSalesAsync();
    }
}
