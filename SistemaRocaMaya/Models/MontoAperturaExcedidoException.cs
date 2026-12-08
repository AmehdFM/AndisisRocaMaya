using System.Globalization;

namespace SistemaRocaMaya.Models;

internal sealed class MontoAperturaExcedidoException(decimal saldoDisponible) :
    InvalidOperationException(Mensaje(saldoDisponible))
{
    public decimal SaldoDisponible { get; } = saldoDisponible;

    internal static string Mensaje(decimal saldoDisponible) =>
        $"El monto inicial supera el saldo disponible en la cuenta Caja (L {saldoDisponible.ToString("N2", CultureInfo.GetCultureInfo("es-HN"))}).";
}
