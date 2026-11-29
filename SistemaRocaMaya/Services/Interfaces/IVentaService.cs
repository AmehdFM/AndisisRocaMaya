using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define ventas integrando inventario, créditos, caja y contabilización comercial automática.
Atributos:
Ninguno.
Métodos:
- ObtenerPorIdAsync(int facturaVentaId): Consulta ventas mediante identificador único.
- ObtenerDetalleAsync(int facturaVentaId): Consulta detalles ordenados por factura.
- ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta): Consulta facturas dentro del período.
- RegistrarAsync(FacturaVenta factura, IReadOnlyList<FacturaVentaDetalle> detalles, Credito? credito = null): Registra venta coordinando operaciones asociadas.
*/
public interface IVentaService
{
    /* Consulta ventas mediante identificador único. */
    Task<FacturaVenta?> ObtenerPorIdAsync(int facturaVentaId);
    /* Consulta detalles ordenados por factura. */
    Task<IReadOnlyList<FacturaVentaDetalle>> ObtenerDetalleAsync(int facturaVentaId);
    /* Consulta facturas dentro del período. */
    Task<IReadOnlyList<FacturaVenta>> ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta);
    /* Registra venta coordinando operaciones asociadas. */
    Task<FacturaVenta> RegistrarAsync(FacturaVenta factura, IReadOnlyList<FacturaVentaDetalle> detalles, Credito? credito = null);
}
