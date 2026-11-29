using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Abre formularios de clientes según permisos y disponibilidad del modelo.
Atributos:
Ninguno.
Métodos:
- CustomersView: Inicializa componentes visuales de clientes.
- CreateCustomer_Click: Abre formulario para crear clientes.
- ViewCustomer_Click: Abre cliente según permisos disponibles.
*/
public partial class CustomersView : UserControl
{
    /* Inicializa componentes visuales de clientes. */
    public CustomersView() => InitializeComponent();

    /* Abre formulario para crear clientes. */
    private void CreateCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsManager: true, IsBusy: false } viewModel) return;
        viewModel.New();
        new CustomerEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    /* Abre cliente según permisos disponibles. */
    private void ViewCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsBusy: false } viewModel ||
            sender is not Button { Tag: Cliente customer }) return;
        viewModel.Edit(customer);
        new CustomerEditWindow(viewModel, !viewModel.IsManager) { Owner = Window.GetWindow(this) }.ShowDialog();
    }
}
