using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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
    public CustomersView()
    {
        InitializeComponent();
        DataContextChanged += CatalogDataContextChanged;
    }

    public CatalogPager Pager { get; } = new();

    private void CatalogDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is CustomersViewModel previous)
            PropertyChangedEventManager.RemoveHandler(previous, OnBusyChanged, nameof(previous.IsBusy));

        if (e.NewValue is CustomersViewModel current)
        {
            PropertyChangedEventManager.AddHandler(current, OnBusyChanged, nameof(current.IsBusy));
            ShowCustomers(current);
        }
        else
        {
            Pager.SetItems(Array.Empty<Cliente>(), "");
        }
    }

    private void OnBusyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is CustomersViewModel { IsBusy: false } viewModel)
            ShowCustomers(viewModel);
    }

    private void ShowCustomers(CustomersViewModel viewModel)
    {
        // La consulta se completa antes de paginar; el filtro escrito puede estar aún sin aplicar.
        var emptyMessage = viewModel.LastOperationSucceeded
            ? string.IsNullOrWhiteSpace(viewModel.SearchText)
                ? "Todavía no hay clientes registrados."
                : "No se encontraron clientes con ese criterio."
            : "";
        Pager.SetItems(viewModel.Customers, emptyMessage);
    }

    /* Abre formulario para crear clientes. */
    private void CreateCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsManager: true, IsBusy: false } viewModel) return;
        viewModel.New();
        new CustomerEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog();
    }

    private void ViewCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Cliente customer })
            OpenCustomer(customer);
    }

    private void CustomersTable_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || e.IsRepeat ||
            e.OriginalSource is not (DataGridCell or DataGridRow or DataGrid) ||
            sender is not DataGrid { SelectedItem: Cliente customer }) return;

        e.Handled = true;
        OpenCustomer(customer);
    }

    /* Abre cliente según permisos disponibles. */
    private void OpenCustomer(Cliente customer)
    {
        if (DataContext is not CustomersViewModel { IsBusy: false } viewModel) return;
        viewModel.Edit(customer);
        new CustomerEditWindow(viewModel, !viewModel.IsManager) { Owner = Window.GetWindow(this) }.ShowDialog();
    }
}
