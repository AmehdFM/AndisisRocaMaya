using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Abre formularios de proveedores y consulta compras del proveedor seleccionado.
Atributos:
Ninguno.
Métodos:
- SuppliersView: Inicializa componentes visuales de proveedores.
- CreateSupplier_Click: Abre formulario para crear proveedores.
- EditSupplier_Click: Abre formulario del proveedor seleccionado.
- Supplier_SelectionChanged: Carga compras del proveedor seleccionado.
*/
public partial class SuppliersView : UserControl
{
    /* Inicializa componentes visuales de proveedores. */
    public SuppliersView() => InitializeComponent();

    /* Abre formulario para crear proveedores. */
    private void CreateSupplier_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SuppliersViewModel { IsManager: true, IsBusy: false } viewModel) return;
        viewModel.New();
        new SupplierEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    /* Abre formulario del proveedor seleccionado. */
    private void EditSupplier_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SuppliersViewModel { IsManager: true, IsBusy: false, SelectedSupplier: not null } viewModel) return;
        viewModel.Edit(viewModel.SelectedSupplier);
        new SupplierEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    /* Carga compras del proveedor seleccionado. */
    private async void Supplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is SuppliersViewModel { IsManager: true, IsBusy: false, SelectedSupplier: not null } viewModel)
            await viewModel.LoadPurchasesAsync();
    }
}
