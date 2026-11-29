namespace SistemaRocaMaya.Models;

/*
Representa movimientos individuales del debe y haber para asientos contables.
Atributos:
- AsientoContableDetalleID: Identifica detalle mediante clave numérica.
- AsientoContableID: Identifica asiento mediante clave numérica.
- CuentaContableID: Identifica cuenta mediante clave numérica.
- Debe: Almacena importe debitado en cuenta.
- Haber: Almacena importe acreditado en cuenta.
Métodos:
Ninguno.
*/
public class AsientoContableDetalle
{
    public int AsientoContableDetalleID { get; set; }
    public int? AsientoContableID { get; set; }
    public int? CuentaContableID { get; set; }
    public decimal? Debe { get; set; }
    public decimal? Haber { get; set; }
}
