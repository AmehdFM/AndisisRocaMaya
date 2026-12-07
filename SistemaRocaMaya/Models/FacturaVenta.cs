namespace SistemaRocaMaya.Models;

/*
Representa ventas facturadas indicando cliente, fecha, modalidad y totales monetarios.
Atributos:
- FacturaVentaID: Identifica factura de venta asociada.
- ClienteID: Identifica cliente mediante clave numérica.
- FacturaVentaCodigo: Almacena código identificador del registro.
- Fecha: Registra fecha de esta operación.
- TipoPago: Distingue contado inmediato de crédito.
- Subtotal: Almacena importe parcial sin impuestos.
- Impuesto: Almacena importe tributario calculado correspondiente.
- Total: Almacena importe final con impuestos.
Métodos:
Ninguno.
*/
public class FacturaVenta
{
    public int FacturaVentaID { get; set; }
    public int? ClienteID { get; set; }
    public string? FacturaVentaCodigo { get; set; }
    public string? FolioExterno { get; set; }
    public DateTime? Fecha { get; set; }
    public TipoPago? TipoPago { get; set; }
    public decimal? Subtotal { get; set; }
    public decimal? Impuesto { get; set; }
    public decimal? Total { get; set; }
}
