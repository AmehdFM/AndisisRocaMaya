using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Carga ventas por sesión y detalles según selecciones administrativas realizadas.
Atributos:
Ninguno.
Métodos:
- SalesView: Inicializa componentes visuales de ventas.
- Session_SelectionChanged: Carga ventas de sesión seleccionada.
- Sale_SelectionChanged: Carga detalles de venta seleccionada.
*/
public partial class SalesView : UserControl
{
    /* Inicializa componentes visuales de ventas. */
    public SalesView() => InitializeComponent();

    /* Carga ventas de sesión seleccionada. */
    private async void Session_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is SalesViewModel { IsManager: true, IsBusy: false, SelectedSession: not null } viewModel)
            await viewModel.LoadSessionSalesAsync();
    }

    /* Carga detalles de venta seleccionada. */
    private async void Sale_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is SalesViewModel { IsManager: true, IsBusy: false, SelectedSale: not null } viewModel)
            await viewModel.LoadSaleDetailsAsync();
    }
}
