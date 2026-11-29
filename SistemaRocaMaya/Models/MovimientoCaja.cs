namespace SistemaRocaMaya.Models;

/*
Representa entradas y salidas monetarias vinculadas con sesiones y comprobantes.
Atributos:
- MovimientoCajaID: Identifica movimiento mediante clave numérica.
- SesionCajaID: Identifica sesión mediante clave numérica.
- FacturaVentaID: Identifica factura de venta asociada.
- AbonoCreditoID: Identifica abono mediante clave numérica.
- FacturaCompraID: Identifica factura de compra asociada.
- Fecha: Registra fecha de esta operación.
- TipoMovimiento: Distingue entradas monetarias de salidas.
- Concepto: Describe motivo del movimiento monetario.
- Monto: Almacena importe del movimiento monetario.
Métodos:
Ninguno.
*/
public class MovimientoCaja
{
    public int MovimientoCajaID { get; set; }
    public int? SesionCajaID { get; set; }
    public int? FacturaVentaID { get; set; }
    public int? AbonoCreditoID { get; set; }
    public int? FacturaCompraID { get; set; }
    public DateTime? Fecha { get; set; }
    public TipoMovimientoCaja? TipoMovimiento { get; set; }
    public string? Concepto { get; set; }
    public decimal? Monto { get; set; }
}
