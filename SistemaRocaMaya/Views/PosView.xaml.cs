using System.Windows;
using System.Windows.Controls;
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
- ChooseCustomer_Click: Abre selector y asigna cliente.
- Checkout_Click: Confirma condiciones y procesa venta.
- ToggleCashSession_Click: Coordina apertura o cierre monetario.
*/
public partial class PosView : UserControl
{
    /* Inicializa componentes visuales para ventas. */
    public PosView()
    {
        InitializeComponent();
    }

    /* Valida cantidad y agrega producto. */
    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy
            || sender is not Button { Tag: Producto product, Parent: Grid grid }) return;
        if (!FormRoot.BindingGroup.CommitEdit()) return;
        var quantityBox = grid.Children.OfType<TextBox>().First();
        if (!int.TryParse(quantityBox.Text, out var quantity) || quantity <= 0)
        {
            viewModel.StatusMessage = "La cantidad debe ser un número entero mayor que cero.";
            return;
        }
        viewModel.Quantity = quantity;
        viewModel.AddProduct(product);
        quantityBox.Text = "1";
    }

    /* Abre selector y asigna cliente. */
    private void ChooseCustomer_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PosViewModel viewModel || viewModel.IsBusy
            || Window.GetWindow(this)?.DataContext is not ShellViewModel shell) return;
        var dialog = new CustomerPickerWindow(viewModel.Customers, viewModel.SelectedCustomer, shell.Customers)
        {
            Owner = Window.GetWindow(this)
        };
        if (dialog.ShowDialog() == true) viewModel.SelectedCustomer = dialog.SelectedCustomer;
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
            if (viewModel.SelectedCustomer is null || viewModel.CreditDueDate is null)
            {
                viewModel.StatusMessage = "Selecciona un cliente y la fecha de vencimiento del crédito.";
                return;
            }
            if (!viewModel.IsManager)
            {
                var authorization = new AuthorizationCodeWindow("registrar la venta a crédito") { Owner = Window.GetWindow(this) };
                if (authorization.ShowDialog() != true) return;
                viewModel.AuthorizationCode = authorization.AuthorizationCode;
            }
            if (MessageBox.Show(Window.GetWindow(this),
                $"¿Registrar L {viewModel.TotalAmount:N2} a crédito para {viewModel.SelectedCustomer.Nombre}?",
                "Confirmar crédito", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                viewModel.AuthorizationCode = "";
                return;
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
        var dialog = new CashSessionWindow(closing, viewModel.ActiveCashSession?.MontoEsperado ?? 0m)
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
