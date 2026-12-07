using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

public partial class CashAmountForm : UserControl
{
    internal event Action<decimal>? Confirmed;
    internal event EventHandler? Cancelled;

    public CashAmountForm() => InitializeComponent();

    internal void ConfigureClosing()
    {
        FormTitle.Text = "Cerrar caja";
        AmountLabel.Text = "Monto final (L)";
        ConfirmButton.Content = "Cerrar caja";
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (AmountFeedback.Validate() && AmountFeedback.ReadAmount() is decimal amount)
            Confirmed?.Invoke(amount);
        else
            AmountBox.Focus();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);
}
