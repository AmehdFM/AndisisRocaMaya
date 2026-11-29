using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Permite buscar clientes existentes o crear clientes para seleccionarlos posteriormente.
Atributos:
- _editor: Conserva editor para crear clientes.
- _customers: Conserva clientes disponibles para selección.
- SelectedCustomer: Expone cliente elegido tras confirmación.
Métodos:
- CustomerPickerWindow: Inicializa búsqueda y selección personalizada.
- RefreshCustomers: Filtra clientes usando búsqueda ingresada.
- SearchBox_TextChanged: Actualiza clientes según búsqueda escrita.
- ShowCreate_Click: Muestra formulario para crear clientes.
- Back_Click: Regresa al listado de clientes.
- Select_Click: Confirma cliente seleccionado del listado.
- Create_Click: Guarda cliente y confirma selección.
- Cancel_Click: Cancela diálogo según disponibilidad operativa.
- OnClosing: Bloquea cierre durante operaciones pendientes.
*/
public partial class CustomerPickerWindow : Window
{
    private readonly CustomersViewModel _editor;
    private readonly IReadOnlyList<Cliente> _customers = [];
    public Cliente? SelectedCustomer { get; private set; }

    /* Inicializa búsqueda y selección personalizada. */
    public CustomerPickerWindow(IEnumerable<Cliente> customers, Cliente? selectedCustomer, CustomersViewModel editor)
    {
        InitializeComponent();
        _editor = editor;
        _customers = customers.ToArray();
        DataContext = editor;
        RefreshCustomers();
        CustomersList.SelectedItem = _customers.FirstOrDefault(customer => customer.ClienteID == selectedCustomer?.ClienteID);
        Loaded += (_, _) => SearchBox.Focus();
    }

    /* Filtra clientes usando búsqueda ingresada. */
    private void RefreshCustomers()
    {
        if (CustomersList is null) return;
        var text = SearchBox.Text.Trim();
        CustomersList.ItemsSource = _customers.Where(customer =>
            (customer.Nombre ?? "").Contains(text, StringComparison.OrdinalIgnoreCase)
            || (customer.Telefono ?? "").Contains(text, StringComparison.OrdinalIgnoreCase)
            || (customer.Identificacion ?? "").Contains(text, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    /* Actualiza clientes según búsqueda escrita. */
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => RefreshCustomers();

    /* Muestra formulario para crear clientes. */
    private void ShowCreate_Click(object sender, RoutedEventArgs e)
    {
        if (!_editor.IsManager) return;
        _editor.New();
        BrowsePanel.Visibility = Visibility.Collapsed;
        BrowseActions.Visibility = Visibility.Collapsed;
        CreatePanel.Visibility = Visibility.Visible;
        CreateActions.Visibility = Visibility.Visible;
        NameBox.Focus();
    }

    /* Regresa al listado de clientes. */
    private void Back_Click(object sender, RoutedEventArgs e)
    {
        CreatePanel.Visibility = Visibility.Collapsed;
        CreateActions.Visibility = Visibility.Collapsed;
        BrowsePanel.Visibility = Visibility.Visible;
        BrowseActions.Visibility = Visibility.Visible;
    }

    /* Confirma cliente seleccionado del listado. */
    private void Select_Click(object sender, RoutedEventArgs e)
    {
        if (CustomersList.SelectedItem is not Cliente customer) return;
        SelectedCustomer = customer;
        DialogResult = true;
    }

    /* Guarda cliente y confirma selección. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (_editor.IsBusy || !FormRoot.BindingGroup.CommitEdit()) return;
        var customer = _editor.EditedCustomer;
        await _editor.SaveAsync();
        if (!_editor.LastOperationSucceeded) return;
        SelectedCustomer = customer;
        DialogResult = true;
    }

    /* Cancela diálogo según disponibilidad operativa. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (!_editor.IsBusy) DialogResult = false;
    }

    /* Bloquea cierre durante operaciones pendientes. */
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_editor.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }
}
