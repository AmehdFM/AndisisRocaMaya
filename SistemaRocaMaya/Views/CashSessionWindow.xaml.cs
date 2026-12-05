using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Permite contar efectivo para confirmar aperturas y cierres de caja.
Atributos:
- _viewModel: Conserva estado del conteo monetario.
- TotalAmount: Expone efectivo total del conteo.
Métodos:
- CashSessionWindow: Inicializa conteo monetario de caja.
- Confirm_Click: Confirma conteo monetario cuando válido.
- Cancel_Click: Cancela diálogo sin confirmar datos.
*/
public partial class CashSessionWindow : Window
{
    private readonly CashCountViewModel _viewModel;
    public decimal TotalAmount => _viewModel.TotalAmount;

    /* Inicializa conteo monetario de caja. */
    public CashSessionWindow(bool isClosing, decimal expectedAmount = 0m)
    {
        InitializeComponent();
        _viewModel = new CashCountViewModel(isClosing, expectedAmount);
        DataContext = _viewModel;
    }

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

    /* Confirma conteo monetario cuando válido. */
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsValid) DialogResult = true;
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
