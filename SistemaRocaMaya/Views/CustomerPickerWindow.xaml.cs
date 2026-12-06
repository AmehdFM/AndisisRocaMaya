using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Assets;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.Views;

public partial class CustomerPickerWindow : Window
{
    private readonly IReadOnlyList<Cliente> _customers;

    public Cliente? SelectedCustomer { get; private set; }

    public CustomerPickerWindow(IEnumerable<Cliente> customers, Cliente? selectedCustomer)
    {
        _customers = customers.ToArray();
        InitializeComponent();
        var size = RocaMayaTokens.Dialog.Sizes.MD;
        Width = size[0];
        Height = size[1];
        RefreshCustomers();
        if (selectedCustomer is not null) CustomersList.SelectedItem = selectedCustomer;
        Loaded += (_, _) => SearchBox.Focus();
    }

    private void RefreshCustomers()
    {
        if (CustomersList is null) return;
        var search = SearchBox.Text.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        var matches = _customers.Where(customer => ClienteService.CoincideConBusqueda(customer, search))
            .OrderByDescending(customer => customer.ClienteID == id).ToArray();
        CustomersList.ItemsSource = matches;
        if (matches.Length == 1) CustomersList.SelectedItem = matches[0];
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => RefreshCustomers();

    private void Customer_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(CustomersList, source) is ListBoxItem)
            Select_Click(sender, e);
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        if (CustomersList.SelectedItem is not Cliente customer) return;
        SelectedCustomer = customer;
        DialogResult = true;
    }
}
