using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

/*
Captura abonos válidos mostrando saldos pendientes del cliente actualmente seleccionado.
Atributos:
- _balance: Conserva saldo pendiente del crédito.
- _amountInput: Almacena texto del importe ingresado.
- PaymentAmount: Expone abono confirmado del cliente.
Métodos:
- CreditPaymentWindow: Inicializa abono mostrando cliente seleccionado.
- Key_Click: Procesa teclas del importe ingresado.
- FullBalance_Click: Establece saldo completo como abono.
- UpdateAmounts: Actualiza importes y habilita confirmación.
- Confirm_Click: Confirma abono válido del cliente.
- Cancel_Click: Cancela diálogo sin confirmar datos.
*/
public partial class CreditPaymentWindow : Window
{
    private readonly decimal _balance;
    private string _amountInput = "0";

    public decimal PaymentAmount { get; private set; }

    /* Inicializa abono mostrando cliente seleccionado. */
    public CreditPaymentWindow(string customerName, decimal balance)
    {
        InitializeComponent();
        _balance = balance;
        CustomerNameText.Text = customerName;
        BalanceText.Text = $"L {balance:N2}";
        UpdateAmounts();
    }

    /* Procesa teclas del importe ingresado. */
    private void Key_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string key })
        {
            return;
        }

        if (key == "C")
        {
            _amountInput = "0";
        }
        else if (key == "⌫")
        {
            _amountInput = _amountInput.Length > 1 ? _amountInput[..^1] : "0";
        }
        else if (key == ".")
        {
            if (!_amountInput.Contains('.'))
            {
                _amountInput += ".";
            }
        }
        else if (_amountInput.Length < 12)
        {
            var decimalIndex = _amountInput.IndexOf('.');
            if (decimalIndex >= 0 && _amountInput.Length - decimalIndex > 2)
            {
                return;
            }

            _amountInput = _amountInput == "0" ? key : _amountInput + key;
        }

        UpdateAmounts();
    }

    /* Establece saldo completo como abono. */
    private void FullBalance_Click(object sender, RoutedEventArgs e)
    {
        _amountInput = _balance.ToString("0.00", CultureInfo.InvariantCulture);
        UpdateAmounts();
    }

    /* Actualiza importes y habilita confirmación. */
    private void UpdateAmounts()
    {
        AmountBox.Text = _amountInput;
        decimal.TryParse(_amountInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount);

        RemainingBalanceText.Text = $"L {Math.Max(0m, _balance - amount):N2}";
        ConfirmButton.IsEnabled = amount > 0 && amount <= _balance;
    }

    /* Confirma abono válido del cliente. */
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfirmButton.IsEnabled
            || !decimal.TryParse(_amountInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
        {
            return;
        }

        PaymentAmount = amount;
        DialogResult = true;
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
