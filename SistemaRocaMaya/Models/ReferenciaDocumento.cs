namespace SistemaRocaMaya.Models;

public sealed record ReferenciaDocumento(string Texto, string? CodigoOriginal, string? Folio)
{
    internal static ReferenciaDocumento CrearVenta(int id, string? codigo, string? folioExterno = null) =>
        CodigoVenta.EsInterno(codigo) ? new(codigo!, codigo, folioExterno) : Crear("Venta", id, codigo, "VEN-", folioExterno);

    internal static ReferenciaDocumento Crear(string tipo, int? id, string? codigo, string prefijoInterno, string? folioExterno = null)
    {
        if (CodigoRegistro.EsMensual(codigo, prefijoInterno.TrimEnd('-')))
            return new(codigo!, codigo, folioExterno);

        var esInterno = codigo?.StartsWith(prefijoInterno, StringComparison.OrdinalIgnoreCase) == true &&
            Guid.TryParseExact(codigo[prefijoInterno.Length..], "N", out _);
        var folio = folioExterno ?? (esInterno || string.IsNullOrWhiteSpace(codigo) ? null : codigo);
        return new(id.HasValue ? $"{tipo} {id}" : codigo ?? "", codigo, folio);
    }

    internal static string? FolioDeEntrada(string? folio, string? codigo, string mnemonico)
    {
        if (!string.IsNullOrWhiteSpace(folio)) return folio.Trim();

        var entrada = codigo?.Trim();
        return string.IsNullOrEmpty(entrada) || CodigoRegistro.EsMensual(entrada.ToUpperInvariant(), mnemonico)
            ? null : entrada;
    }

    public string TextoParaReporte => Folio is null || Folio == Texto ? Texto : $"{Texto}\nFolio {Folio}";
}
