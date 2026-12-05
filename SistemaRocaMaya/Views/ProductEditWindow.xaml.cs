using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Presenta formularios para guardar productos y controlar cierres durante operaciones.
Atributos:
- _viewModel: Conserva estado del producto editado.
Métodos:
- ProductEditWindow: Inicializa formulario con inventario recibido.
- Create_Click: Valida formulario y guarda cambios.
- Cancel_Click: Cancela diálogo según disponibilidad operativa.
- OnClosing: Bloquea cierre durante operaciones pendientes.
*/
public partial class ProductEditWindow : Window
{
    private readonly InventoryViewModel _viewModel;

    /* Inicializa formulario con inventario recibido. */
    public ProductEditWindow(InventoryViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        var isNew = viewModel.EditedProduct.ProductoID == 0;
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
        if (_viewModel.IsBusy || !FormRoot.BindingGroup.CommitEdit()) return;
        NameFeedback.ErrorMessage = null;
        CodeFeedback.ErrorMessage = null;
        CostFeedback.ErrorMessage = null;
        PriceFeedback.ErrorMessage = null;

        await _viewModel.SaveAsync(CostInput.Text, PriceInput.Text);
        if (_viewModel.ProductError is { } error)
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
        else if (_viewModel.LastOperationSucceeded)
        {
            DialogResult = true;
        }
    }

    /* Cancela diálogo según disponibilidad operativa. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.IsBusy) DialogResult = false;
    }

    /* Bloquea cierre durante operaciones pendientes. */
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }
}
