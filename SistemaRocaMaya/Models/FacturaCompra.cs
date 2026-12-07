using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaRocaMaya.Models;

/*
Representa compras facturadas indicando proveedor, fecha, modalidad y totales monetarios.
Atributos:
- FacturaCompraID: Identifica factura de compra asociada.
- ProveedorID: Identifica proveedor mediante clave numérica.
- FacturaCompraCodigo: Almacena código identificador del registro.
- Fecha: Registra fecha de esta operación.
- TipoPago: Distingue contado inmediato de crédito.
- Subtotal: Almacena importe parcial sin impuestos.
- Impuesto: Almacena importe tributario calculado correspondiente.
- Total: Almacena importe final con impuestos.
Métodos:
Ninguno.
*/
public class FacturaCompra
{
    public int FacturaCompraID { get; set; }
    public int? ProveedorID { get; set; }
    public string? FacturaCompraCodigo { get; set; }
    public string? FolioExterno { get; set; }
    public DateTime? Fecha { get; set; }
    public TipoPago? TipoPago { get; set; }
    public decimal? Subtotal { get; set; }
    public decimal? Impuesto { get; set; }
    public decimal? Total { get; set; }

    [NotMapped]
    public ReferenciaDocumento Referencia => ReferenciaDocumento.Crear("Compra", FacturaCompraID, FacturaCompraCodigo, "COM-", FolioExterno);
}
