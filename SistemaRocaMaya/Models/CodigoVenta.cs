using System.Globalization;

namespace SistemaRocaMaya.Models;

internal static class CodigoVenta
{
    internal static bool EsInterno(string? codigo) =>
        CodigoRegistro.EsMensual(codigo, CodigoRegistro.Venta) || EsDiarioHistorico(codigo);

    private static bool EsDiarioHistorico(string? codigo) =>
        codigo is { Length: 12 } &&
        codigo.StartsWith(CodigoRegistro.Venta, StringComparison.OrdinalIgnoreCase) &&
        DateOnly.TryParseExact(codigo.AsSpan(2, 6), "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) &&
        int.TryParse(codigo.AsSpan(8), NumberStyles.None, CultureInfo.InvariantCulture, out var consecutivo) &&
        consecutivo > 0;
}
