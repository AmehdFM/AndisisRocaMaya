using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Globalization;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Coordina selección de productos clientes cobros y sesiones de caja.
Atributos:
Ninguno.
Métodos:
- PosView: Inicializa componentes visuales para ventas.
- AddProduct_Click: Valida cantidad y agrega producto.
- ClearCart_Click: Solicita confirmación antes de vaciar la venta.
- PaymentSelection_Changed: Aplica la selección de pago o cliente inmediatamente.
- CreateCustomer_Click: Abre formulario y selecciona el cliente creado.
- Checkout_Click: Confirma condiciones y procesa venta.
- ToggleCashSession_Click: Coordina apertura o cierre monetario.
*/
public partial class PosView : UserControl
{
    internal Action<CartItemViewModel, int>? ChangePracticeQuantity { get; set; }

    /* Inicializa componentes visuales para ventas. */
    public PosView()
    {
        InitializeComponent();
    }

    /* Agrega una unidad o incrementa la fila existente. */
    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy
            || sender is not Button { Tag: Producto product }) return;
        if (!FormRoot.BindingGroup.CommitEdit()) return;
        viewModel.AddProduct(product);
    }

    private int AvailableQuantity(CartItemViewModel item) => DataContext is PosViewModel model
        ? model.GetAvailableQuantity(item)
        : ChangePracticeQuantity is null ? 0 : item.Product.Cantidad ?? 0;

    private bool IsValidQuantity(TextBox box, string text) =>
        box.DataContext is CartItemViewModel item
        && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var quantity)
        && quantity > 0 && quantity <= AvailableQuantity(item);

    private bool TryChangeQuantity(CartItemViewModel item, int quantity)
    {
        if (DataContext is PosViewModel model) return model.TryChangeQuantity(item, quantity);
        if (ChangePracticeQuantity is not { } change) return false;

        change(item, quantity);
        return true;
    }

    private void Quantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (sender is not TextBox box) return;
        var proposed = box.Text.Remove(box.SelectionStart, box.SelectionLength).Insert(box.SelectionStart, e.Text);
        e.Handled = !IsValidQuantity(box, proposed);
        if (e.Handled) ShowQuantityError(box);
    }

    private void Quantity_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    private void Quantity_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (sender is not TextBox box || e.DataObject.GetData(DataFormats.UnicodeText) is not string text)
        {
            e.CancelCommand();
            return;
        }
        var proposed = box.Text.Remove(box.SelectionStart, box.SelectionLength).Insert(box.SelectionStart, text);
        if (!IsValidQuantity(box, proposed))
        {
            e.CancelCommand();
            ShowQuantityError(box);
        }
    }

    private void Quantity_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox { DataContext: CartItemViewModel item } box || box.Text.Length == 0
            || (DataContext is not PosViewModel && ChangePracticeQuantity is null)) return;
        if (IsValidQuantity(box, box.Text) && int.TryParse(box.Text, out var quantity)
            && TryChangeQuantity(item, quantity))
        {
            if (box.Parent is FieldFeedback field) field.ErrorMessage = null;
            return;
        }
        box.SetCurrentValue(TextBox.TextProperty, item.Quantity.ToString(CultureInfo.InvariantCulture));
        ShowQuantityError(box);
    }

    private void Quantity_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (sender is TextBox { DataContext: CartItemViewModel item } box && box.Text.Length == 0)
        {
            box.SetCurrentValue(TextBox.TextProperty, item.Quantity.ToString(CultureInfo.InvariantCulture));
            if (box.Parent is FieldFeedback field) field.ErrorMessage = "Ingrese una cantidad.";
        }
    }

    private void ShowQuantityError(TextBox box)
    {
        if (box.Parent is FieldFeedback field && box.DataContext is CartItemViewModel item)
            field.ErrorMessage = $"Ingrese una cantidad de 1 a {AvailableQuantity(item)}.";
    }

    /* Confirma únicamente el borrado completo de la venta actual. */
    private void ClearCart_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy || viewModel.CartItems.Count == 0) return;
        if (ConfirmationWindow.AskDestructive(Window.GetWindow(this), "Vaciar venta",
            "¿Deseas quitar todos los productos de la venta actual?", "Vaciar venta"))
            viewModel.ClearCart();
    }

    /* Aplica los ComboBox sin esperar a confirmar el resto del formulario. */
    private void PaymentSelection_Changed(object sender, SelectionChangedEventArgs e)
    {
        FormRoot.BindingGroup.CommitEdit();
        if (sender is ComboBox { SelectedItem: Cliente, Parent: FieldFeedback field }) field.ErrorMessage = null;
    }

    /* Reutiliza el formulario de clientes y selecciona el registro guardado. */
    private async void CreateCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy
            || Window.GetWindow(this)?.DataContext is not ShellViewModel shell) return;
        shell.Customers.New();
        var customer = shell.Customers.EditedCustomer;
        var dialog = new CustomerEditWindow(shell.Customers) { Owner = Window.GetWindow(this) };
        if (dialog.ShowDialog() != true) return;
        await viewModel.LoadCustomersAsync();
        viewModel.SelectedCustomer = viewModel.Customers.FirstOrDefault(item => item.ClienteID == customer.ClienteID);
    }

    /* Confirma condiciones y procesa venta. */
    private async void Checkout_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy || viewModel.CartItems.Count == 0
            || !FormRoot.BindingGroup.CommitEdit()) return;
        if (viewModel.SelectedPaymentMethod == TipoPago.Contado)
        {
            var dialog = new CashCheckoutWindow(viewModel.TotalAmount) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() != true) return;
            viewModel.CashReceived = dialog.ReceivedAmount;
        }
        else
        {
            if (viewModel.SelectedCustomer is null)
            {
                CustomerFeedback.ErrorMessage = "Seleccione un cliente para el crédito.";
                return;
            }
            if (!viewModel.IsManager)
            {
                var authorization = new AuthorizationCodeWindow("registrar la venta a crédito") { Owner = Window.GetWindow(this) };
                if (authorization.ShowDialog() != true) return;
                viewModel.AuthorizationCode = authorization.AuthorizationCode;
            }
        }
        await viewModel.CheckoutAsync();
    }

    /* Coordina apertura o cierre monetario. */
    private async void ToggleCashSession_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy) return;
        var closing = viewModel.IsCashOpen;
        if (!closing && !viewModel.CanOpenCashWithoutAuthorization)
        {
            var authorization = new AuthorizationCodeWindow("abrir la caja", viewModel.ValidateOpeningCodeAsync) { Owner = Window.GetWindow(this) };
            if (authorization.ShowDialog() != true) return;
            viewModel.AuthorizationCode = authorization.AuthorizationCode;
        }
        var dialog = new CashSessionWindow(closing, viewModel.ActiveCashSession?.MontoEsperado ?? 0m,
            useManualAmount: !viewModel.IsManager)
        {
            Owner = Window.GetWindow(this)
        };
        if (dialog.ShowDialog() != true)
        {
            viewModel.AuthorizationCode = "";
            return;
        }
        if (closing)
        {
            viewModel.ClosingAmount = dialog.TotalAmount;
            await viewModel.CloseCashAsync();
        }
        else
        {
            viewModel.OpeningAmount = dialog.TotalAmount;
            await viewModel.OpenCashAsync();
        }
    }
}
