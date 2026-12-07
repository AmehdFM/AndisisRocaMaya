using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services;

internal static class GeneradorCodigoRegistro
{
    // La consulta y la inserción deben compartir la transacción de escritura.
    internal static async Task<string> GenerarAsync(IQueryable<string?> codigos, string mnemonico, DateOnly fecha)
    {
        var prefijo = CodigoRegistro.Prefijo(mnemonico, fecha);
        var longitud = prefijo.Length + CodigoRegistro.LongitudConsecutivo;
        var existentes = await codigos.Where(codigo =>
                codigo != null && codigo.Length == longitud && codigo.ToLower().StartsWith(prefijo))
            .Select(codigo => codigo!).ToListAsync();

        return CodigoRegistro.Siguiente(prefijo, existentes);
    }
}
