using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Abre formularios de productos y carga historiales del inventario seleccionado.
Atributos:
Ninguno.
Métodos:
- InventoryView: Inicializa componentes visuales del inventario.
- CreateProduct_Click: Abre formulario para crear productos.
- EditProduct_Click: Abre formulario del producto seleccionado.
- Product_SelectionChanged: Carga historial del producto seleccionado.
*/
public partial class InventoryView : UserControl
{
    /* Inicializa componentes visuales del inventario. */
    public InventoryView() => InitializeComponent();

    /* Abre formulario para crear productos. */
    private void CreateProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not InventoryViewModel { IsManager: true, IsBusy: false } viewModel) return;
        viewModel.New();
        new ProductEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    /* Abre formulario del producto seleccionado. */
    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not InventoryViewModel { IsManager: true, IsBusy: false, SelectedProduct: not null } viewModel) return;
        viewModel.Edit(viewModel.SelectedProduct);
        new ProductEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    /* Carga historial del producto seleccionado. */
    private async void Product_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is InventoryViewModel { IsManager: true, IsBusy: false, SelectedProduct: not null } viewModel)
            await viewModel.LoadHistoryAsync();
    }
}
