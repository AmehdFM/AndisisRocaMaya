using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CashSessionForm : UserControl
{
    internal event EventHandler? Confirmed;
    internal event EventHandler? Cancelled;

    public CashSessionForm() => InitializeComponent();

    private void Quantity_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !AcceptsQuantity((TextBox)sender, e.Text);

    private void Quantity_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space) e.Handled = true;
    }

    private void Quantity_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text ||
            !AcceptsQuantity((TextBox)sender, text))
            e.CancelCommand();
    }

    private static bool AcceptsQuantity(TextBox field, string replacement)
    {
        var text = field.Text.Remove(field.SelectionStart, field.SelectionLength)
            .Insert(field.SelectionStart, replacement);
        return CashDenominationEntryViewModel.TryParseQuantity(text, out _);
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CashCountViewModel { IsValid: true }) Confirmed?.Invoke(this, EventArgs.Empty);
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);
}
