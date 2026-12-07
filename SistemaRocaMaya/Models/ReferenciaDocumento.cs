namespace SistemaRocaMaya.Models;

public sealed record ReferenciaDocumento(string Texto, string? CodigoOriginal, string? Folio)
{
    internal static ReferenciaDocumento CrearVenta(int id, string? codigo) =>
        CodigoVenta.EsInterno(codigo) ? new(codigo!, codigo, null) : Crear("Venta", id, codigo, "VEN-");

    internal static ReferenciaDocumento Crear(string tipo, int? id, string? codigo, string prefijoInterno)
    {
        if (CodigoRegistro.EsMensual(codigo, prefijoInterno.TrimEnd('-').ToLowerInvariant()))
            return new(codigo!, codigo, null);

        var esInterno = codigo?.StartsWith(prefijoInterno, StringComparison.OrdinalIgnoreCase) == true &&
            Guid.TryParseExact(codigo[prefijoInterno.Length..], "N", out _);
        var folio = esInterno || string.IsNullOrWhiteSpace(codigo) ? null : codigo;
        return new(id.HasValue ? $"{tipo} {id}" : codigo ?? "", codigo, folio);
    }

    public string TextoParaReporte => Folio is null || Folio == Texto ? Texto : $"{Texto}\nFolio {Folio}";
}
