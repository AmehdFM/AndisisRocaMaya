using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Factories;

/*
Centraliza creación de entidades comerciales vacías utilizadas por las operaciones.
Atributos:
Ninguno.
Métodos:
- CrearProveedor: Crea proveedor con datos vacíos.
- CrearProducto: Crea producto con datos vacíos.
- CrearFacturaCompra: Crea factura de compra vacía.
- CrearFacturaCompraDetalle: Crea detalle de compra vacío.
- CrearCliente: Crea cliente con datos vacíos.
- CrearFacturaVenta: Crea factura de venta vacía.
- CrearCredito: Crea crédito con datos vacíos.
- CrearAbonoCredito: Crea abono con datos vacíos.
- CrearFacturaVentaDetalle: Crea detalle de venta vacío.
- CrearSesionCaja: Crea sesión de caja vacía.
- CrearMovimientoCaja: Crea movimiento de caja vacío.
- CrearPeriodoContable: Crea período contable inicialmente vacío.
- CrearCuentaContable: Crea cuenta contable inicialmente vacía.
- CrearAsientoContable: Crea asiento contable inicialmente vacío.
- CrearAsientoContableDetalle: Crea detalle contable inicialmente vacío.
- CrearUsuario: Crea usuario con datos vacíos.
- CrearConfiguracion: Crea configuración con datos vacíos.
*/
public static class ModelFactory
{
    /* Crea proveedor con datos vacíos. */
    public static Proveedor CrearProveedor() => new();

    /* Crea producto con datos vacíos. */
    public static Producto CrearProducto() => new();

    /* Crea factura de compra vacía. */
    public static FacturaCompra CrearFacturaCompra() => new();

    /* Crea detalle de compra vacío. */
    public static FacturaCompraDetalle CrearFacturaCompraDetalle() => new();

    /* Crea cliente con datos vacíos. */
    public static Cliente CrearCliente() => new();

    /* Crea factura de venta vacía. */
    public static FacturaVenta CrearFacturaVenta() => new();

    /* Crea crédito con datos vacíos. */
    public static Credito CrearCredito() => new();

    /* Crea abono con datos vacíos. */
    public static AbonoCredito CrearAbonoCredito() => new();

    /* Crea detalle de venta vacío. */
    public static FacturaVentaDetalle CrearFacturaVentaDetalle() => new();

    /* Crea sesión de caja vacía. */
    public static SesionCaja CrearSesionCaja() => new();

    /* Crea movimiento de caja vacío. */
    public static MovimientoCaja CrearMovimientoCaja() => new();

    /* Crea período contable inicialmente vacío. */
    public static PeriodoContable CrearPeriodoContable() => new();

    /* Crea cuenta contable inicialmente vacía. */
    public static CuentaContable CrearCuentaContable() => new();

    /* Crea asiento contable inicialmente vacío. */
    public static AsientoContable CrearAsientoContable() => new();

    /* Crea detalle contable inicialmente vacío. */
    public static AsientoContableDetalle CrearAsientoContableDetalle() => new();

    /* Crea usuario con datos vacíos. */
    public static Usuario CrearUsuario() => new();

    /* Crea configuración con datos vacíos. */
    public static Configuracion CrearConfiguracion() => new();
}
