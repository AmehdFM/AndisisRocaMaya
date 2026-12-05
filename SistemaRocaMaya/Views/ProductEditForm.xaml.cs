using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class ProductEditForm : UserControl
{
    public event EventHandler? Saved;
    public event EventHandler? Cancelled;

    public ProductEditForm() => InitializeComponent();

    internal void FocusName() => NameInput.Focus();

    public void Prepare(InventoryViewModel viewModel, bool lockSupplier = false)
    {
        DataContext = viewModel;
        SupplierPicker.IsEnabled = !lockSupplier;
        SupplierPicker.SelectedValue = viewModel.EditedProduct.ProveedorID ?? 0;
        CostInput.Clear();
        PriceInput.Clear();
        NameFeedback.ErrorMessage = CodeFeedback.ErrorMessage = CostFeedback.ErrorMessage = PriceFeedback.ErrorMessage = null;
        var isNew = viewModel.EditedProduct.ProductoID == 0;
        FormTitle.Text = isNew ? "Crear producto" : "Editar producto";
        CodeFields.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
        CostFields.Visibility = isNew ? Visibility.Visible : Visibility.Collapsed;
        PriceFeedback.Visibility = CostFields.Visibility;
        EditPriceInput.Visibility = isNew ? Visibility.Collapsed : Visibility.Visible;
    }

    /* Presenta los importes válidos con dos decimales al salir del campo. */
    private void Amount_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextBox input && ProductoService.TryParseAmount(input.Text, out var amount))
            input.Text = amount.ToString("F2", CultureInfo.InvariantCulture);
    }

    /* Valida formulario y guarda cambios. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not InventoryViewModel { IsBusy: false } viewModel ||
            Validation.GetHasError(EditPriceInput) || !FormRoot.BindingGroup.CommitEdit()) return;
        NameFeedback.ErrorMessage = null;
        CodeFeedback.ErrorMessage = null;
        CostFeedback.ErrorMessage = null;
        PriceFeedback.ErrorMessage = null;

        await viewModel.SaveAsync(CostInput.Text, PriceInput.Text);
        if (viewModel.ProductError is { } error)
        {
            var feedback = error.Field switch
            {
                nameof(Producto.Nombre) => NameFeedback,
                nameof(Producto.ProductoCodigo) => CodeFeedback,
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
            viewModel.EditedProduct.ProveedorID = supplier.ProveedorID == 0 ? null : supplier.ProveedorID;
    }
}
