using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina conteos físicos de efectivo para aperturas y cierres diarios.

Atributos:
- _expectedAmount: Conserva efectivo esperado para cierre.
- Rows: Agrupa denominaciones del conteo físico.
- TitleText: Presenta título del conteo solicitado.
- ActionLabel: Presenta acción correspondiente al conteo.
- ExpectedPanelVisibility: Controla visibilidad del importe esperado.
- TotalAmount: Calcula importe total del conjunto.
- ExpectedAmountText: Presenta efectivo esperado con formato.
- TotalText: Presenta importe total con formato.
- IsValid: Comprueba cantidades enteras no negativas.

Métodos:
- CashCountViewModel(): Prepara denominaciones según conteo solicitado.
*/
public class CashCountViewModel : ObservableObject
{
    private readonly decimal _expectedAmount;

    public ObservableCollection<CashDenominationEntryViewModel> Rows { get; } = [];
    public string TitleText { get; }
    public string ActionLabel { get; }
    public Visibility ExpectedPanelVisibility { get; }
    public decimal TotalAmount => Rows.Sum(row => row.Subtotal);
    public string ExpectedAmountText => $"L {_expectedAmount:N2}";
    public string TotalText => $"L {TotalAmount:N2}";
    public bool IsValid => Rows.All(row => int.TryParse(row.QuantityText, out var quantity) && quantity >= 0);

    /* Prepara denominaciones según conteo solicitado. */
    public CashCountViewModel(bool isClosing, decimal expectedAmount)
    {
        _expectedAmount = expectedAmount;
        TitleText = isClosing ? "Cerrar caja" : "Abrir caja";
        ActionLabel = isClosing ? "Guardar cierre" : "Abrir caja";
        ExpectedPanelVisibility = isClosing ? Visibility.Visible : Visibility.Collapsed;
        foreach (var denomination in new decimal[] { 0.01m, 0.05m, 0.10m, 0.20m, 0.50m, 1, 2, 5, 10, 20, 50, 100, 200, 500 }
                     .Where(denomination => isClosing || denomination >= 1m))
        {
            var row = new CashDenominationEntryViewModel(denomination);
            row.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName != nameof(CashDenominationEntryViewModel.QuantityText)) return;
                OnPropertyChanged(nameof(TotalText));
                OnPropertyChanged(nameof(IsValid));
            };
            Rows.Add(row);
        }
    }
}
