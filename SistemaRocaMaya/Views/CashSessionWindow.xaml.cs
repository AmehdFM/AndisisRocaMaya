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
        CountForm.CancelButton.IsCancel = true;
        CountForm.Confirmed += (_, _) => DialogResult = true;
        CountForm.Cancelled += (_, _) => DialogResult = false;
    }
}
