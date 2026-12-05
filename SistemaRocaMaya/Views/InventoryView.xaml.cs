using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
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

        var draft = ProductDetailsTab.Visibility == Visibility.Visible ? viewModel.EditedProduct : null;
        viewModel.New();
        try
        {
            new ProductEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
        }
        finally
        {
            if (draft is not null) viewModel.EditedProduct = draft;
        }
    }

    /* Abre formulario del producto seleccionado. */
    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not InventoryViewModel { IsManager: true, IsBusy: false } viewModel) return;
        var product = (sender as Button)?.Tag as Producto ?? viewModel.SelectedProduct;
        if (product is null) return;
        viewModel.Edit(product);
        ShowEditor(viewModel);
    }

    private void ShowEditor(InventoryViewModel viewModel)
    {
        if (!viewModel.ShowProductEditor)
        {
            new ProductEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
            return;
        }

        Editor.Prepare(viewModel);
        ProductDetailsTab.Visibility = Visibility.Visible;
        ProductPanelTabs.SelectedItem = ProductDetailsTab;
    }

    private void CloseEditor(object? sender, EventArgs e)
    {
        ProductPanelTabs.SelectedItem = KardexTab;
        ProductDetailsTab.Visibility = Visibility.Collapsed;
    }

    /* Carga historial del producto seleccionado. */
    private async void Product_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is not ListBox { IsVisible: true, SelectedItem: Producto product } ||
            DataContext is not InventoryViewModel { IsManager: true, IsBusy: false } viewModel) return;
        viewModel.SelectedProduct = product;
        await viewModel.LoadHistoryAsync();
    }
}
