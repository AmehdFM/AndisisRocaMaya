namespace SistemaRocaMaya.Models;

/*
Representa productos vendidos indicando cantidades, precios, costos, impuestos y subtotales.
Atributos:
- FacturaVentaDetalleID: Identifica detalle mediante clave numérica.
- FacturaVentaID: Identifica factura de venta asociada.
- ProductoID: Identifica producto mediante clave numérica.
- Cantidad: Almacena cantidad de unidades registradas.
- PrecioUnitario: Almacena precio por unidad vendida.
- CostoUnitario: Almacena costo por unidad registrada.
- Impuesto: Almacena importe tributario calculado correspondiente.
- Subtotal: Almacena importe parcial sin impuestos.
Métodos:
Ninguno.
*/
public class FacturaVentaDetalle
{
    public int FacturaVentaDetalleID { get; set; }
    public int? FacturaVentaID { get; set; }
    public int? ProductoID { get; set; }
    public int? Cantidad { get; set; }
    public decimal? PrecioUnitario { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? Impuesto { get; set; }
    public decimal? Subtotal { get; set; }
}
