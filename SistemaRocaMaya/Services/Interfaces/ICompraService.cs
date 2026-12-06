using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define compras coordinando inventario, movimientos monetarios y sus asientos contables.
Atributos:
Ninguno.
Métodos:
- ObtenerPorIdAsync(int facturaCompraId): Consulta compras mediante identificador único.
- ObtenerDetalleAsync(int facturaCompraId): Consulta detalles ordenados por factura.
- ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta): Consulta facturas dentro del período.
- ObtenerPorProveedorAsync(int proveedorId, DateOnly desde, DateOnly hasta): Filtra compras del proveedor seleccionado.
- RegistrarAsync: Registra la compra y los cambios de precio de sus productos.
*/
public interface ICompraService
{
    /* Consulta compras mediante identificador único. */
    Task<FacturaCompra?> ObtenerPorIdAsync(int facturaCompraId);
    /* Consulta detalles ordenados por factura. */
    Task<IReadOnlyList<FacturaCompraDetalle>> ObtenerDetalleAsync(int facturaCompraId);
    /* Consulta facturas dentro del período. */
    Task<IReadOnlyList<FacturaCompra>> ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta);
    /* Filtra compras del proveedor seleccionado. */
    Task<IReadOnlyList<FacturaCompra>> ObtenerPorProveedorAsync(int proveedorId, DateOnly desde, DateOnly hasta);
    /* Registra compra coordinando operaciones asociadas. */
    Task<FacturaCompra> RegistrarAsync(FacturaCompra factura, IReadOnlyList<FacturaCompraDetalle> detalles,
        IReadOnlyDictionary<int, decimal>? preciosVenta = null);
}
