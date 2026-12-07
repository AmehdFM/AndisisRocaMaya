using System.Globalization;

namespace SistemaRocaMaya.Models;

internal static class CodigoRegistro
{
    internal const string Venta = "VT";
    internal const string Compra = "COM";
    internal const string Cliente = "CLI";
    internal const string Proveedor = "PROV";
    internal const string Producto = "PROD";
    internal const string Credito = "CRE";
    internal const string SesionCaja = "CAJA";
    internal const string Usuario = "USR";
    internal const string PeriodoContable = "PER";
    internal const string AsientoContable = "ASI";
    internal const string CuentaContable = "CTA";

    internal const int LongitudConsecutivo = 4;
    internal const int CapacidadMensual = 1000;

    internal static string Prefijo(string mnemonico, DateOnly fecha) =>
        mnemonico + fecha.ToString("MMyy", CultureInfo.InvariantCulture);

    internal static bool EsMensual(string? codigo, string mnemonico) =>
        codigo is not null && codigo.Length == mnemonico.Length + 8 &&
        codigo.StartsWith(mnemonico, StringComparison.Ordinal) &&
        int.TryParse(codigo.AsSpan(mnemonico.Length, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var mes) &&
        mes is >= 1 and <= 12 &&
        codigo.AsSpan(mnemonico.Length, 8).IndexOfAnyExceptInRange('0', '9') == -1 &&
        codigo[mnemonico.Length + 4] == '0';

    internal static string Siguiente(string prefijo, IEnumerable<string> existentes)
    {
        var usados = new bool[CapacidadMensual];
        foreach (var codigo in existentes)
        {
            if (codigo.Length == prefijo.Length + LongitudConsecutivo &&
                codigo.StartsWith(prefijo, StringComparison.Ordinal) &&
                codigo.AsSpan(prefijo.Length).IndexOfAnyExceptInRange('0', '9') == -1 &&
                int.TryParse(codigo.AsSpan(prefijo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var numero) &&
                numero < CapacidadMensual)
                usados[numero] = true;
        }

        var siguiente = Array.IndexOf(usados, false);
        if (siguiente < 0)
            throw new InvalidOperationException($"Se agotaron los 1,000 códigos mensuales de la serie {prefijo}.");

        return prefijo + siguiente.ToString("D4", CultureInfo.InvariantCulture);
    }
}
