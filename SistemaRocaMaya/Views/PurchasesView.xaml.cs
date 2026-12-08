using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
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
        UnitCostInput.LostKeyboardFocus += Amount_LostKeyboardFocus;
        SalePriceInput.LostKeyboardFocus += Amount_LostKeyboardFocus;
        Loaded += (_, _) => UpdatePurchaseDate();
        Unloaded += (_, _) => _purchaseDateTimer.Stop();
        Unloaded += (_, _) => (DataContext as PurchasesViewModel)?.CancelPendingFilterRefresh();
        _purchaseDateTimer.Tick += (_, _) => UpdatePurchaseDate();
    }

    internal Action ShowTourCart()
    {
        var line = new PurchaseEntryViewModel(new Producto { Nombre = "Producto de ejemplo" }, 3, 25m, 35m);
        var rowsBinding = BindingOperations.GetBindingBase(PurchaseCartGrid, ItemsControl.ItemsSourceProperty);
        var totalBinding = BindingOperations.GetBindingBase(PurchaseTotalLabel, TextBlock.TextProperty);
        PurchaseCartGrid.ItemsSource = new[] { line };
        PurchaseTotalLabel.Text = $"L {line.LineTotal:N2}";
        return () =>
        {
            BindingOperations.SetBinding(PurchaseCartGrid, ItemsControl.ItemsSourceProperty, rowsBinding);
            BindingOperations.SetBinding(PurchaseTotalLabel, TextBlock.TextProperty, totalBinding);
        };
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
            Window.GetWindow(this)?.DataContext is not ShellViewModel shell ||
            DataContext is not PurchasesViewModel viewModel) return;
        if (PurchaseTabs.SelectedItem == HistoryTab)
        {
            await viewModel.LoadHistoryIfNeededAsync();
            return;
        }
        viewModel.CancelPendingFilterRefresh();
        if (PurchaseTabs.SelectedItem == SuppliersTab)
            await shell.Suppliers.LoadAsync();
    }

    private async void Supplier_Saved(object? sender, EventArgs e)
    {
        if (DataContext is PurchasesViewModel { IsBusy: false } viewModel)
            await viewModel.ReloadSuppliersAsync();
    }

    private async void SupplierHistory_Requested(object? sender, Proveedor supplier)
    {
        if (DataContext is not PurchasesViewModel { IsBusy: false } viewModel) return;
        await viewModel.OpenSupplierHistoryAsync(supplier.ProveedorID);
        PurchaseTabs.SelectedItem = HistoryTab;
    }

    private async void CreateProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PurchasesViewModel { IsManager: true, IsBusy: false, SelectedSupplier: { } supplier } purchases ||
            Window.GetWindow(this) is not { DataContext: ShellViewModel shell } owner)
        {
            SupplierPicker.Focus();
            return;
        }

        PurchaseProductSavedCard.Clear();
        var inventory = shell.Inventory;
        await inventory.LoadAsync();
        if (!inventory.LastOperationSucceeded) return;
        inventory.New();
        inventory.EditedProduct.ProveedorID = supplier.ProveedorID;
        var editor = new ProductEditWindow(inventory, lockSupplier: true) { Owner = owner };
        if (editor.ShowDialog() == true && inventory.LastSavedProduct is { } product)
        {
            PurchaseProductSavedCard.Show(inventory.SaveConfirmation);
            await purchases.SelectNewProductAsync(product.ProductoID);
        }
    }

    private void AddToCart_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PurchasesViewModel { IsBusy: false } viewModel) return;
        SupplierFeedback.ErrorMessage = viewModel.HasSupplier ? null : "Seleccione un proveedor.";
        ProductFeedback.ErrorMessage = viewModel.HasSupplier && viewModel.SelectedProduct is null ? "Seleccione un producto." : null;
        if (!viewModel.HasSupplier || viewModel.SelectedProduct is null ||
            !(QuantityFeedback.Validate() & ValidatePrices(viewModel))) return;
        viewModel.Quantity = int.Parse(QuantityInput.Text, NumberStyles.None, CultureInfo.InvariantCulture);
        viewModel.UnitCost = CostFeedback.ReadAmount()!.Value;
        viewModel.SalePrice = PriceFeedback.ReadAmount();
        viewModel.AddProduct();
        if (viewModel.ProductRows.Count > 0) CartFeedback.ErrorMessage = null;
    }

    private bool ValidatePrices(PurchasesViewModel viewModel) => FieldFeedback.ValidatePrices(CostFeedback, PriceFeedback,
        viewModel.PreviousSalePrice, viewModel.MinimumPurchasePrice);

    private void Amount_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (DataContext is PurchasesViewModel { SelectedProduct: not null } viewModel) ValidatePrices(viewModel);
    }

    private void PurchaseSelection_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox { SelectedItem: not null, Parent: FieldFeedback field }) field.ErrorMessage = null;
    }

    private async void Buy_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PurchasesViewModel { IsManager: true, IsBusy: false } viewModel) return;
        SupplierFeedback.ErrorMessage = viewModel.HasSupplier ? null : "Seleccione un proveedor.";
        CartFeedback.ErrorMessage = viewModel.ProductRows.Count == 0 ? "Agregue un producto al carrito." : null;
        if (!viewModel.HasSupplier || viewModel.ProductRows.Count == 0) return;

        UpdatePurchaseDate();
        await viewModel.RegisterPurchaseAsync();
    }
}
