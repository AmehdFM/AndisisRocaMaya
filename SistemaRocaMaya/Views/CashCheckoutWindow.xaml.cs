using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

/*
Recibe efectivo y calcula diferencias para confirmar cobros de ventas.
Atributos:
- _total: Conserva total requerido para cobro.
- ReceivedAmount: Expone efectivo recibido tras confirmación.
- _amountInput: Almacena texto del importe ingresado.
Métodos:
- CashCheckoutWindow: Inicializa cobro según total recibido.
- Key_Click: Procesa teclas del importe ingresado.
- Exact_Click: Establece importe exacto del cobro.
- UpdateAmounts: Actualiza importes y habilita confirmación.
- Confirm_Click: Confirma efectivo suficiente para cobro.
- Cancel_Click: Cancela diálogo sin confirmar datos.
- FormatMoney: Formatea importes monetarios en lempiras.
*/
public partial class CashCheckoutWindow : Window
{
    private readonly decimal _total;
    public decimal ReceivedAmount { get; private set; }
    private string _amountInput = "0";

    /* Inicializa cobro según total recibido. */
    public CashCheckoutWindow(decimal total)
    {
        InitializeComponent();
        _total = total;
        TotalText.Text = FormatMoney(_total);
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

    /* Establece importe exacto del cobro. */
    private void Exact_Click(object sender, RoutedEventArgs e)
    {
        _amountInput = _total.ToString("0.00", CultureInfo.InvariantCulture);
        UpdateAmounts();
    }

    /* Actualiza importes y habilita confirmación. */
    private void UpdateAmounts()
    {
        AmountBox.Text = _amountInput;
        decimal.TryParse(_amountInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var received);

        var isEnough = received >= _total;
        DifferenceLabel.Text = isEnough ? "Cambio a entregar" : "Falta por cobrar";
        DifferenceText.Text = FormatMoney(Math.Abs(_total - received));
        ConfirmButton.IsEnabled = _total > 0 && isEnough;
    }

    /* Confirma efectivo suficiente para cobro. */
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (ConfirmButton.IsEnabled)
        {
            ReceivedAmount = decimal.Parse(_amountInput, CultureInfo.InvariantCulture);
            DialogResult = true;
        }
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    /* Formatea importes monetarios en lempiras. */
    private static string FormatMoney(decimal amount) => $"L {amount:0.00}";
}
