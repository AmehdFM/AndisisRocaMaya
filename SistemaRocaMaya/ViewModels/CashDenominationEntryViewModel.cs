using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SistemaRocaMaya.ViewModels;

/*
Representa cantidades contadas por denominación y calcula sus subtotales monetarios.

Atributos:
- _quantityText: Recibe cantidad contada por denominación.
- Denomination: Conserva valor monetario por unidad.
- Subtotal: Calcula importe contado por denominación.
- DenominationText: Presenta denominación monetaria con formato.
- SubtotalText: Presenta subtotal contado con formato.

Métodos:
- CashDenominationEntryViewModel(): Conserva denominación del efectivo contado.
*/
public partial class CashDenominationEntryViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SubtotalText))]
    private string _quantityText = "0";

    public decimal Denomination { get; }
    public decimal Subtotal => TryParseQuantity(QuantityText, out var quantity) ? Denomination * quantity : 0m;
    public string DenominationText => $"L {Denomination:N0}";
    public string SubtotalText => $"L {Subtotal:N0}";

    internal static bool TryParseQuantity(string text, out int quantity) =>
        int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out quantity);

    /* Conserva denominación del efectivo contado. */
    public CashDenominationEntryViewModel(decimal denomination)
    {
        Denomination = denomination;
    }
}
