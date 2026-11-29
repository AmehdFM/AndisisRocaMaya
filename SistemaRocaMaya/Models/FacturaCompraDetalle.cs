namespace SistemaRocaMaya.Models;

/*
Representa productos comprados con cantidades disponibles, costos, impuestos y subtotales.
Atributos:
- FacturaCompraDetalleID: Identifica detalle mediante clave numérica.
- FacturaCompraID: Identifica factura de compra asociada.
- ProductoID: Identifica producto mediante clave numérica.
- Cantidad: Almacena cantidad de unidades registradas.
- CantidadDisponible: Indica unidades compradas todavía disponibles.
- CostoUnitario: Almacena costo por unidad registrada.
- Impuesto: Almacena importe tributario calculado correspondiente.
- Subtotal: Almacena importe parcial sin impuestos.
Métodos:
Ninguno.
*/
public class FacturaCompraDetalle
{
    public int FacturaCompraDetalleID { get; set; }
    public int? FacturaCompraID { get; set; }
    public int? ProductoID { get; set; }
    public int? Cantidad { get; set; }
    public int? CantidadDisponible { get; set; }
    public decimal? CostoUnitario { get; set; }
    public decimal? Impuesto { get; set; }
    public decimal? Subtotal { get; set; }
}
