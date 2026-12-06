using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Views;

/*
Captura abonos válidos mostrando saldos pendientes del cliente actualmente seleccionado.
Atributos:
- _balance: Conserva saldo pendiente del crédito.
- _amountInput: Almacena texto del importe ingresado.
- PaymentAmount: Expone abono confirmado del cliente.
Métodos:
- CreditPaymentWindow: Inicializa abono mostrando cliente seleccionado.
- ApplyInput: Procesa teclas del importe ingresado.
- FullBalance_Click: Establece saldo completo como abono.
- UpdateAmounts: Actualiza importes y habilita confirmación.
- Confirm_Click: Confirma abono válido del cliente.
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
        var size = RocaMayaTokens.Dialog.Sizes.MD;
        Width = size[0];
        Height = size[1];
        _balance = balance;
        CustomerNameText.Text = customerName;
        BalanceText.Text = $"L {balance:N2}";
        UpdateAmounts();
        Loaded += (_, _) => AmountBox.Focus();
    }

    private void Key_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string key }) ApplyInput(key);
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        base.OnPreviewTextInput(e);
        if (e.Text.Length == 1 && (char.IsAsciiDigit(e.Text[0]) || e.Text is "." or ","))
        {
            ApplyInput(e.Text == "," ? "." : e.Text);
            e.Handled = true;
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key is Key.Back or Key.Delete)
        {
            ApplyInput(e.Key == Key.Back ? "⌫" : "C");
            e.Handled = true;
        }
    }

    /* Procesa teclas del importe ingresado. */
    private void ApplyInput(string key)
    {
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

        UpdateAmounts(validate: true);
    }

    /* Establece saldo completo como abono. */
    private void FullBalance_Click(object sender, RoutedEventArgs e)
    {
        _amountInput = _balance.ToString("0.00", CultureInfo.InvariantCulture);
        UpdateAmounts(validate: true);
    }

    /* Actualiza importes y habilita confirmación. */
    private void UpdateAmounts(bool validate = false)
    {
        AmountBox.Text = _amountInput;
        decimal.TryParse(_amountInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount);

        RemainingBalanceText.Text = $"L {Math.Max(0m, _balance - amount):N2}";
        AmountFeedback.ErrorMessage = !validate ? null : amount <= 0 ? "Ingrese un importe mayor que cero."
            : amount > _balance ? "El abono no puede superar el saldo pendiente." : null;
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
}
