using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaRocaMaya.Views;

/* Recibe efectivo desde el teclado y calcula el cambio antes de confirmar el cobro. */
public partial class CashCheckoutWindow : Window
{
    private readonly decimal _total;
    public decimal ReceivedAmount { get; private set; }

    /* Inicializa el cobro con el total de la venta. */
    public CashCheckoutWindow(decimal total)
    {
        InitializeComponent();
        _total = total;
        TotalText.Text = FormatMoney(_total);
        UpdateAmounts();
    }

    /* Coloca el foco en el campo para comenzar a escribir. */
    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        AmountBox.Focus();
        AmountBox.SelectAll();
    }

    /* Permite borrar y escribir números decimales sin signos ni separadores de miles. */
    private static bool IsValidInput(string text) => text is "" or "."
        || decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out _);

    /* Valida el texto que quedaría después de escribir o reemplazar una selección. */
    private void Amount_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        var proposed = AmountBox.Text.Remove(AmountBox.SelectionStart, AmountBox.SelectionLength)
            .Insert(AmountBox.SelectionStart, e.Text);
        e.Handled = !IsValidInput(proposed);
        if (e.Handled) AmountFeedback.ErrorMessage = "Ingrese un importe válido.";
    }

    /* Impide introducir espacios en el importe. */
    private void Amount_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    /* Aplica las mismas restricciones al pegar desde el portapapeles. */
    private void Amount_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text)
        {
            e.CancelCommand();
            return;
        }
        var proposed = AmountBox.Text.Remove(AmountBox.SelectionStart, AmountBox.SelectionLength)
            .Insert(AmountBox.SelectionStart, text);
        if (!IsValidInput(proposed))
        {
            e.CancelCommand();
            AmountFeedback.ErrorMessage = "Ingrese un importe válido.";
        }
    }

    /* Convierte el importe válido y lo redondea a dos decimales. */
    private bool TryGetReceivedAmount(out decimal amount)
    {
        if (!decimal.TryParse(AmountBox.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount))
            return false;
        amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        return true;
    }

    /* Actualiza el cambio mientras se escribe. */
    private void Amount_TextChanged(object sender, TextChangedEventArgs e)
    {
        AmountFeedback.ErrorMessage = null;
        UpdateAmounts();
    }

    /* Presenta el importe con dos decimales al salir del campo. */
    private void Amount_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (!TryGetReceivedAmount(out var amount))
        {
            AmountFeedback.ErrorMessage = "Ingrese la cantidad recibida.";
            return;
        }
        AmountBox.Text = amount.ToString("F2", CultureInfo.InvariantCulture);
        AmountFeedback.ErrorMessage = amount < _total ? "La cantidad recibida debe cubrir el total." : null;
    }

    /* Ajusta la cantidad recibida al total y devuelve el foco al campo. */
    private void Adjust_Click(object sender, RoutedEventArgs e)
    {
        AmountBox.Text = _total.ToString("F2", CultureInfo.InvariantCulture);
        AmountBox.Focus();
        AmountBox.SelectAll();
    }

    /* Habilita el cobro solamente cuando la cantidad recibida cubre el total. */
    private void UpdateAmounts()
    {
        var isValid = TryGetReceivedAmount(out var received);
        DifferenceText.Text = FormatMoney(isValid ? Math.Max(received - _total, 0m) : 0m);
        ConfirmButton.IsEnabled = _total > 0 && isValid && received >= _total;
    }

    /* Confirma mediante Enter o clic únicamente un importe suficiente. */
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (_total <= 0 || !TryGetReceivedAmount(out var received) || received < _total) return;
        ReceivedAmount = received;
        DialogResult = true;
    }

    /* Cancela el cobro sin registrar la venta. */
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    /* Formatea los importes en lempiras. */
    private static string FormatMoney(decimal amount) => $"L {amount:0.00}";
}
