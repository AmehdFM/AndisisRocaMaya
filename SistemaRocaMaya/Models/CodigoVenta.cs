using System.Globalization;

namespace SistemaRocaMaya.Models;

internal static class CodigoVenta
{
    public const int LongitudConsecutivo = 4;
    public const int UltimoConsecutivo = 9999;

    public static string Prefijo(DateTime fecha) => "vt" + fecha.ToString("yyMMdd", CultureInfo.InvariantCulture);

    public static string Formatear(string prefijo, int consecutivo) =>
        prefijo + consecutivo.ToString("D4", CultureInfo.InvariantCulture);

    public static bool TryLeerConsecutivo(string codigo, string prefijo, out int consecutivo)
    {
        consecutivo = 0;
        return codigo.Length == prefijo.Length + LongitudConsecutivo &&
            codigo.StartsWith(prefijo, StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(codigo.AsSpan(prefijo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out consecutivo) &&
            consecutivo > 0;
    }

    public static bool EsDiario(string? codigo) =>
        codigo is { Length: 12 } &&
        codigo.StartsWith("vt", StringComparison.OrdinalIgnoreCase) &&
        DateOnly.TryParseExact(codigo.AsSpan(2, 6), "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) &&
        TryLeerConsecutivo(codigo, codigo[..8], out _);
}
