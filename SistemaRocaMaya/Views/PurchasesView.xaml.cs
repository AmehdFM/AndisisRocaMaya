using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class PurchasesView : UserControl
{
    private readonly DispatcherTimer _purchaseDateTimer = new();

    public PurchasesView()
    {
        InitializeComponent();
        Loaded += (_, _) => UpdatePurchaseDate();
        Unloaded += (_, _) => _purchaseDateTimer.Stop();
        Unloaded += (_, _) => (DataContext as PurchasesViewModel)?.CancelPendingFilterRefresh();
        _purchaseDateTimer.Tick += (_, _) => UpdatePurchaseDate();
    }

    private void UpdatePurchaseDate()
    {
        var now = DateTime.Now;
        PurchaseDateLabel.Text = now.ToString("dd/MM/yyyy");
        _purchaseDateTimer.Interval = now.Date.AddDays(1) - now;
        _purchaseDateTimer.Start();
    }

    private async void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, PurchaseTabs) ||
            Window.GetWindow(this)?.DataContext is not ShellViewModel shell) return;
        if (PurchaseTabs.SelectedItem == SuppliersTab)
            await shell.Suppliers.LoadAsync();
        else if (PurchaseTabs.SelectedItem == HistoryTab && DataContext is PurchasesViewModel viewModel)
            await viewModel.LoadHistoryIfNeededAsync();
    }

    private async void Supplier_Saved(object? sender, EventArgs e)
    {
        if (DataContext is PurchasesViewModel { IsBusy: false } viewModel)
            await viewModel.ReloadSuppliersAsync();
    }

    private async void SupplierHistory_Requested(object? sender, Proveedor supplier)
    {
        if (DataContext is not PurchasesViewModel { IsBusy: false } viewModel) return;
        if (sender is SuppliersView { DataContext: SuppliersViewModel suppliers })
            await viewModel.OpenSupplierHistoryAsync(supplier.ProveedorID, suppliers.StartDate, suppliers.EndDate);
        PurchaseTabs.SelectedItem = HistoryTab;
        HistoryTabs.SelectedItem = SupplierHistoryTab;
    }

    private async void CreateProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PurchasesViewModel { IsManager: true, IsBusy: false, SelectedSupplier: { } supplier } purchases ||
            Window.GetWindow(this) is not { DataContext: ShellViewModel shell } owner)
        {
            SupplierPicker.Focus();
            return;
        }

        var inventory = shell.Inventory;
        await inventory.LoadAsync();
        if (!inventory.LastOperationSucceeded) return;
        inventory.New();
        inventory.EditedProduct.ProveedorID = supplier.ProveedorID;
        var editor = new ProductEditWindow(inventory, lockSupplier: true) { Owner = owner };
        if (editor.ShowDialog() == true && inventory.LastSavedProduct is { } product)
            await purchases.SelectNewProductAsync(product.ProductoID);
    }

    private void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is PurchasesViewModel viewModel && !Validation.GetHasError(QuantityInput) &&
            !Validation.GetHasError(UnitCostInput) && !Validation.GetHasError(SalePriceInput))
            viewModel.AddProduct();
    }

    private async void Buy_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PurchasesViewModel { IsManager: true, IsBusy: false } viewModel) return;
        if (viewModel.SelectedSupplier is null || viewModel.ProductRows.Count == 0)
        {
            MessageBox.Show(Window.GetWindow(this), "Selecciona el proveedor y agrega productos al carrito.",
                "Registrar compra", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        UpdatePurchaseDate();
        await viewModel.RegisterPurchaseAsync();
    }
}
