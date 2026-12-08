namespace SistemaRocaMaya.Models;

/*
Representa asientos contables vinculados con operaciones financieras y períodos registrados.
Atributos:
- AsientoContableID: Identifica asiento mediante clave numérica.
- PeriodoContableID: Identifica período mediante clave numérica.
- FacturaVentaID: Identifica factura de venta asociada.
- FacturaCompraID: Identifica factura de compra asociada.
- AbonoCreditoID: Identifica abono mediante clave numérica.
- MovimientoCajaID: Identifica movimiento mediante clave numérica.
- AsientoContableCodigo: Almacena código identificador del registro.
- Fecha: Registra fecha de esta operación.
- Descripcion: Describe motivo del asiento contable.
Métodos:
Ninguno.
*/
public class AsientoContable
{
    public int AsientoContableID { get; set; }
    public int? PeriodoContableID { get; set; }
    public int? FacturaVentaID { get; set; }
    public int? FacturaCompraID { get; set; }
    public int? AbonoCreditoID { get; set; }
    public int? MovimientoCajaID { get; set; }
    public int? SesionCajaID { get; set; }
    public string? AsientoContableCodigo { get; set; }
    public DateTime? Fecha { get; set; }
    public string? Descripcion { get; set; }
}
