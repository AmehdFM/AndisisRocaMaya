using System.Windows;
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

    /* Confirma conteo monetario cuando válido. */
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsValid) DialogResult = true;
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
