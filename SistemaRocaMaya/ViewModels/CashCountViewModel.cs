using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina conteos físicos de efectivo para aperturas y cierres diarios.

Atributos:
- _expectedAmount: Conserva efectivo esperado para cierre.
- Rows: Agrupa denominaciones del conteo físico.
- TitleText: Presenta título del conteo solicitado.
- ActionLabel: Presenta acción correspondiente al conteo.
- IsClosing: Indica si corresponde mostrar el importe esperado.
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
    public bool IsClosing { get; }
    public decimal TotalAmount => Rows.Sum(row => row.Subtotal);
    public string ExpectedAmountText => $"L {_expectedAmount.ToString(_expectedAmount == decimal.Truncate(_expectedAmount) ? "N0" : "N2")}";
    public string TotalText => $"L {TotalAmount:N0}";
    public bool IsValid => Rows.All(row => CashDenominationEntryViewModel.TryParseQuantity(row.QuantityText, out _));

    /* Prepara denominaciones según conteo solicitado. */
    public CashCountViewModel(bool isClosing, decimal expectedAmount)
    {
        _expectedAmount = expectedAmount;
        TitleText = isClosing ? "Cerrar caja" : "Abrir caja";
        ActionLabel = isClosing ? "Guardar cierre" : "Abrir caja";
        IsClosing = isClosing;
        foreach (var denomination in new[] { 1, 2, 5, 10, 20, 50, 100, 200, 500 })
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
