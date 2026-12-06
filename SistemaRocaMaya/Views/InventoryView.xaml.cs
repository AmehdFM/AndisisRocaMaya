using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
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
        if (DataContext is not InventoryViewModel { IsManager: true, IsBusy: false, ShowProductCatalog: true } viewModel) return;

        viewModel.New();
        ShowEditor(viewModel);
        ProductEditor.FocusName();
    }

    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: Producto product } ||
            DataContext is not InventoryViewModel { IsManager: true, IsBusy: false, ShowProductCatalog: true } viewModel) return;

        if (!ReferenceEquals(ProductCatalogList.SelectedItem, product))
            ProductCatalogList.SelectedItem = product;
        else if (ProductEditor.Visibility == Visibility.Collapsed)
        {
            viewModel.Edit(product);
            ShowEditor(viewModel);
        }
        ProductEditor.FocusName();
    }

    private void CatalogProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, sender) || sender is not ListBox { IsVisible: true } catalog ||
            DataContext is not InventoryViewModel { IsManager: true, ShowProductCatalog: true } viewModel) return;

        if (catalog.SelectedItem is not Producto product)
        {
            ProductEditor.Visibility = Visibility.Collapsed;
            return;
        }

        if (viewModel.IsBusy) return;
        viewModel.Edit(product);
        ShowEditor(viewModel);
    }

    private void ShowEditor(InventoryViewModel viewModel)
    {
        ProductEditor.Prepare(viewModel);
        ProductEditor.Visibility = Visibility.Visible;
    }

    private void ProductEditor_Closed(object? sender, EventArgs e)
    {
        ProductCatalogList.SelectedItem = null;
        ProductEditor.Visibility = Visibility.Collapsed;
    }

    private void ProductCatalog_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false && ProductEditor is not null)
            ProductEditor.Visibility = Visibility.Collapsed;
    }

    /* Carga historial del producto seleccionado. */
    private async void Product_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, sender) ||
            sender is not Selector { IsVisible: true } selector ||
            DataContext is not InventoryViewModel { IsManager: true } viewModel) return;
        viewModel.SelectedProduct = selector.SelectedItem as Producto;
        if (viewModel.SelectedProduct is not null) await viewModel.LoadHistoryAsync();
    }

    private void KardexProduct_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || sender is not ComboBox picker ||
            DataContext is not InventoryViewModel { IsManager: true } viewModel ||
            !int.TryParse(picker.Text.Trim(), out var id)) return;

        e.Handled = true;
        var product = viewModel.Products.FirstOrDefault(item => item.ProductoID == id);
        if (product is null)
        {
            viewModel.StatusMessage = $"No se encontró un producto con el código {id}.";
            return;
        }

        picker.SelectedItem = product;
        picker.IsDropDownOpen = false;
    }
}
