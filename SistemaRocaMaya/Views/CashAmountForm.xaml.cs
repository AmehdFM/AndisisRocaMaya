using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Views;

public partial class CashAmountForm : UserControl
{
    internal event Action<decimal>? Confirmed;
    internal event EventHandler? Cancelled;

    public CashAmountForm() => InitializeComponent();

    internal void SetOpeningLimit(decimal available) =>
        AmountFeedback.AmountConstraint = amount => amount > available ? MontoAperturaExcedidoException.Mensaje(available) : null;

    internal void ShowOpeningError(string message)
    {
        AmountFeedback.ErrorMessage = message;
        AmountBox.Focus();
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        // The opening transaction checks the latest balance, even when the preview limit has changed.
        if (AmountFeedback.Validate(checkAmountConstraint: false) && AmountFeedback.ReadAmount() is decimal amount)
            Confirmed?.Invoke(amount);
        else
            AmountBox.Focus();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);
}
