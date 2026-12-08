using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define cuentas, períodos y asientos contables derivados de operaciones comerciales.
Atributos:
Ninguno.
Métodos:
- ObtenerCuentasAsync(): Lista cuentas ordenadas por código.
- CrearCuentaAsync(CuentaContable cuenta): Registra cuenta contable previamente validada.
- ActualizarCuentaAsync(CuentaContable cuenta): Actualiza cuenta preservando clasificación utilizada.
- ObtenerPeriodosAsync(): Lista períodos ordenados desde recientes.
- CrearPeriodoAsync(PeriodoContable periodo): Crea período validando fechas configuradas.
- CerrarPeriodoAsync(int periodoContableId): Cierra período contable previamente finalizado.
- RegistrarAsientoAsync(AsientoContable asiento, IReadOnlyList<AsientoContableDetalle> detalles): Registra asiento validando equilibrio contable.
- RegistrarCompraAsync(int facturaCompraId): Contabiliza compra distribuyendo importes correspondientes.
- RegistrarVentaAsync(int facturaVentaId): Contabiliza venta incluyendo costos asociados.
- RegistrarAbonoAsync(int abonoCreditoId): Contabiliza abono distribuyendo importes correspondientes.
- RegistrarMovimientoCajaAsync(int movimientoCajaId): Obtiene asiento correspondiente al movimiento.
*/
public interface IContabilidadService
{
    /* Lista cuentas ordenadas por código. */
    Task<IReadOnlyList<CuentaContable>> ObtenerCuentasAsync();
    Task<IReadOnlyList<CuentaContable>> ObtenerCuentasConMovimientosAsync(DateOnly hasta);
    Task<decimal> ObtenerSaldoCajaAsync(DateTime hasta);
    /* Registra cuenta contable previamente validada. */
    Task<CuentaContable> CrearCuentaAsync(CuentaContable cuenta);
    /* Actualiza cuenta preservando clasificación utilizada. */
    Task<CuentaContable> ActualizarCuentaAsync(CuentaContable cuenta);
    /* Lista períodos ordenados desde recientes. */
    Task<IReadOnlyList<PeriodoContable>> ObtenerPeriodosAsync();
    /* Crea período validando fechas configuradas. */
    Task<PeriodoContable> CrearPeriodoAsync(PeriodoContable periodo);
    /* Cierra período contable previamente finalizado. */
    Task CerrarPeriodoAsync(int periodoContableId);
    /* Registra asiento validando equilibrio contable. */
    Task<AsientoContable> RegistrarAsientoAsync(AsientoContable asiento, IReadOnlyList<AsientoContableDetalle> detalles);
    /* Contabiliza compra distribuyendo importes correspondientes. */
    Task<AsientoContable> RegistrarCompraAsync(int facturaCompraId);
    /* Contabiliza venta incluyendo costos asociados. */
    Task<AsientoContable> RegistrarVentaAsync(int facturaVentaId);
    /* Contabiliza abono distribuyendo importes correspondientes. */
    Task<AsientoContable> RegistrarAbonoAsync(int abonoCreditoId);
    /* Obtiene asiento correspondiente al movimiento. */
    Task<AsientoContable> RegistrarMovimientoCajaAsync(int movimientoCajaId);
    Task<AsientoContable> RegistrarAjusteCierreAsync(int sesionCajaId, DateTime fecha);
}
