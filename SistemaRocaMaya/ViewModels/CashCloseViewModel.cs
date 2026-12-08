using CommunityToolkit.Mvvm.ComponentModel;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.ViewModels;

internal sealed partial class CashCloseViewModel : ObservableObject
{
    private readonly PosViewModel _pos;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Difference), nameof(DifferenceMessage), nameof(CanAudit))]
    private string _countedText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Difference), nameof(DifferenceMessage), nameof(CanAudit))]
    private ResumenCierreCaja _summary;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAudit))]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanAudit))]
    private bool _isAuditUnlocked;

    [ObservableProperty]
    private IReadOnlyList<CashAuditRow> _movements = [];

    [ObservableProperty]
    private string _statusMessage = "";

    internal CashCloseViewModel(PosViewModel pos, ResumenCierreCaja summary)
    {
        _pos = pos;
        _summary = summary;
    }

    public decimal? Difference => ProductoService.TryParseAmount(CountedText, out var amount)
        ? amount - Summary.MontoEsperado : null;

    public string DifferenceMessage => Difference switch
    {
        null => "",
        0m => "Cuadre correcto. Diferencia L 0.00",
        < 0m => $"Faltante de L {-Difference.Value:N2}",
        _ => $"Sobrante de L {Difference.Value:N2}"
    };

    public bool CanAudit => !IsBusy && !IsAuditUnlocked && Difference is not null and not 0m;

    internal async Task<bool> UnlockAuditAsync(string code)
    {
        if (!CanAudit || await _pos.AuditCashCloseAsync(Summary.SesionCajaID, code) is not { } movements)
            return false;

        Movements = movements.Select(CashAuditRow.FromMovement).ToArray();
        IsAuditUnlocked = true;
        return true;
    }

    internal async Task<bool> ConfirmAsync(decimal amount)
    {
        if (IsBusy) return false;

        IsBusy = true;
        StatusMessage = "";
        try
        {
            await _pos.CloseCashAsync(Summary, amount);
            if (_pos.LastOperationSucceeded) return true;

            StatusMessage = _pos.StatusMessage;
            var fresh = await _pos.ReadCashCloseSummaryAsync(Summary.SesionCajaID);
            if (fresh != Summary)
            {
                Summary = fresh;
                IsAuditUnlocked = false;
                Movements = [];
            }
            return false;
        }
        catch (Exception ex)
        {
            if (string.IsNullOrWhiteSpace(StatusMessage)) StatusMessage = ex.Message;
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}

internal sealed record CashAuditRow(DateTime? Fecha, string Tipo, string? Concepto, decimal Monto)
{
    internal static CashAuditRow FromMovement(MovimientoCaja movement) => new(movement.Fecha,
        movement.TipoMovimiento == TipoMovimientoCaja.Egreso ? "Egreso"
        : movement.FacturaVentaID.HasValue ? "Venta en efectivo"
        : movement.AbonoCreditoID.HasValue ? "Abono a crédito" : "Otro ingreso",
        movement.Concepto, movement.Monto ?? 0m);
}
