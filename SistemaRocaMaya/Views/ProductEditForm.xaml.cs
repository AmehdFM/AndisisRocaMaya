using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class ProductEditForm : UserControl
{
    private (string? Name, int? SupplierId, decimal? Cost, decimal? SalePrice) _originalValues;

    public event EventHandler? Saved;
    public event EventHandler? Cancelled;

    public ProductEditForm()
    {
        InitializeComponent();
        CostInput.LostKeyboardFocus += Amount_LostKeyboardFocus;
        PriceInput.LostKeyboardFocus += Amount_LostKeyboardFocus;
    }

    internal void FocusName() => NameInput.Focus();

    public void Prepare(InventoryViewModel viewModel, bool lockSupplier = false, bool showLogo = false)
    {
        var product = viewModel.EditedProduct;
        _originalValues = EditableValues(product);
        DataContext = viewModel;
        HeaderLogo.Visibility = showLogo ? Visibility.Visible : Visibility.Collapsed;
        SupplierPicker.IsEnabled = !lockSupplier;
        SupplierPicker.SelectedValue = product.ProveedorID ?? 0;
        var isNew = product.ProductoID == 0;
        CostFeedback.Rule = isNew ? FieldRule.Cost : FieldRule.OptionalCost;
        PriceFeedback.Rule = isNew || product.PrecioVenta.HasValue ? FieldRule.SalePrice : FieldRule.OptionalSalePrice;
        CostInput.Text = product.Costo?.ToString("F2", CultureInfo.InvariantCulture) ?? "";
        PriceInput.Text = product.PrecioVenta?.ToString("F2", CultureInfo.InvariantCulture) ?? "";
        NameFeedback.ErrorMessage = CostFeedback.ErrorMessage = PriceFeedback.ErrorMessage = null;
        FormTitle.Text = isNew ? "Crear producto" : "Editar producto";
        CodeFields.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
        UpdateSupplierFields(product);
    }

    private void Amount_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) =>
        FieldFeedback.ValidatePrices(CostFeedback, PriceFeedback);

    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not InventoryViewModel { IsBusy: false } viewModel ||
            !(NameFeedback.Validate() & FieldFeedback.ValidatePrices(CostFeedback, PriceFeedback)) ||
            !FormRoot.BindingGroup.CommitEdit()) return;

        var product = viewModel.EditedProduct;
        if (product.ProductoID != 0)
        {
            product.Costo = CostFeedback.ReadAmount();
            product.PrecioVenta = PriceFeedback.ReadAmount();
            if (EditableValues(product) == _originalValues)
            {
                Cancelled?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (!ConfirmationWindow.AskWarning(Window.GetWindow(this), "Cambios en el producto",
                    "Editar los datos de un producto puede generar diferencias con los registros de compras, ventas o inventario. Se recomienda cancelar si el cambio no es necesario.",
                    "Guardar cambios")) return;
        }

        await viewModel.SaveAsync(CostInput.Text, PriceInput.Text);
        if (viewModel.ProductError is { } error)
        {
            var feedback = error.Field switch
            {
                nameof(Producto.Nombre) => NameFeedback,
                nameof(Producto.Costo) => CostFeedback,
                _ => PriceFeedback
            };
            feedback.ErrorMessage = error.Message;
        }
        else if (viewModel.LastOperationSucceeded)
        {
            Saved?.Invoke(this, EventArgs.Empty);
        }
    }

    /* Cancela diálogo según disponibilidad operativa. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Cancelled?.Invoke(this, EventArgs.Empty);
    }

    private void Supplier_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is InventoryViewModel viewModel && SupplierPicker.SelectedItem is Proveedor supplier)
        {
            var product = viewModel.EditedProduct;
            product.ProveedorID = supplier.ProveedorID == 0 ? null : supplier.ProveedorID;
            UpdateSupplierFields(product);
        }
    }

    private void UpdateSupplierFields(Producto product)
    {
        SupplierDetails.Visibility = product.ProveedorID.HasValue ? Visibility.Visible : Visibility.Collapsed;
        AmountFields.Visibility = product.ProductoID != 0 || product.ProveedorID is null
            ? Visibility.Visible : Visibility.Collapsed;
    }

    private static (string? Name, int? SupplierId, decimal? Cost, decimal? SalePrice) EditableValues(Producto product) =>
        (product.Nombre?.Trim(), product.ProveedorID, product.Costo, product.PrecioVenta);
}
