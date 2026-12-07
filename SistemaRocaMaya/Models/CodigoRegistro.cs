using System.Globalization;

namespace SistemaRocaMaya.Models;

internal static class CodigoRegistro
{
    internal const string Venta = "vt";
    internal const string Compra = "com";
    internal const string Cliente = "cli";
    internal const string Proveedor = "prov";
    internal const string Producto = "prod";
    internal const string Credito = "cre";
    internal const string SesionCaja = "caja";
    internal const string Usuario = "usr";
    internal const string PeriodoContable = "per";
    internal const string AsientoContable = "asi";

    internal const int LongitudConsecutivo = 4;

    internal static string Prefijo(string mnemonico, DateOnly fecha) =>
        mnemonico + fecha.ToString("MMyy", CultureInfo.InvariantCulture);

    internal static bool EsMensual(string? codigo, string mnemonico) =>
        codigo is not null && codigo.Length == mnemonico.Length + 8 &&
        codigo.StartsWith(mnemonico, StringComparison.OrdinalIgnoreCase) &&
        int.TryParse(codigo.AsSpan(mnemonico.Length, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var mes) &&
        mes is >= 1 and <= 12 &&
        codigo.AsSpan(mnemonico.Length).IndexOfAnyExceptInRange('0', '9') == -1;

    internal static string Siguiente(string prefijo, IEnumerable<string> existentes)
    {
        var ultimo = -1;
        foreach (var codigo in existentes)
        {
            if (codigo.Length == prefijo.Length + LongitudConsecutivo &&
                codigo.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase) &&
                codigo.AsSpan(prefijo.Length).IndexOfAnyExceptInRange('0', '9') == -1 &&
                int.TryParse(codigo.AsSpan(prefijo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var numero))
                ultimo = Math.Max(ultimo, numero);
        }

        if (ultimo == 9999)
            throw new InvalidOperationException($"Se agotaron los 10,000 códigos mensuales de la serie {prefijo}.");

        return prefijo + (ultimo + 1).ToString("D4", CultureInfo.InvariantCulture);
    }
}
