using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define reportes contables, financieros, crediticios y comerciales consultando operaciones registradas.
Atributos:
Ninguno.
Métodos:
- ObtenerLibroDiarioAsync(DateOnly desde, DateOnly hasta): Construye diario contable del período.
- ObtenerLibroMayorAsync(int cuentaId, DateOnly desde, DateOnly hasta): Construye mayor con saldos acumulados.
- ObtenerVentasSesionAsync(int sesionCajaId): Lista facturas y productos de una sesión.
- ObtenerKardexAsync(int productoId, DateOnly desde, DateOnly hasta): Construye movimientos valorizados del producto.
- ObtenerEstadoResultadosAsync(DateOnly desde, DateOnly hasta): Calcula ingresos, costos y utilidad.
- ObtenerSituacionFinancieraAsync(DateOnly fechaCorte): Calcula equilibrio patrimonial al corte.
- ObtenerAntiguedadSaldosAsync(DateOnly fechaCorte): Clasifica saldos históricos según mora.
- ObtenerIndicadoresAsync(DateOnly desde, DateOnly hasta): Calcula razones financieras del período.
- ObtenerHistorialComprasProveedorAsync(int? proveedorId, DateOnly desde, DateOnly hasta): Compara costos históricos del proveedor.
*/
public interface IReporteService
{
    Task<DateOnly?> ObtenerPrimeraFechaContableAsync();
    Task<IReadOnlyList<IndicadorFinanciero>> ObtenerIndicadoresMesAsync(DateOnly mes);

    /* Construye diario contable del período. */
    Task<IReadOnlyList<FilaDiario>> ObtenerLibroDiarioAsync(DateOnly desde, DateOnly hasta);
    /* Construye mayor con saldos acumulados. */
    Task<IReadOnlyList<FilaMayor>> ObtenerLibroMayorAsync(int cuentaId, DateOnly desde, DateOnly hasta);
    /* Lista facturas y productos de una sesión. */
    Task<IReadOnlyList<VentaSesion>> ObtenerVentasSesionAsync(int sesionCajaId);
    /* Construye movimientos valorizados del producto. */
    Task<IReadOnlyList<FilaKardex>> ObtenerKardexAsync(int productoId, DateOnly desde, DateOnly hasta);
    /* Calcula ingresos, costos y utilidad. */
    Task<EstadoResultadosReporte> ObtenerEstadoResultadosAsync(DateOnly desde, DateOnly hasta);
    /* Calcula equilibrio patrimonial al corte. */
    Task<SituacionFinancieraReporte> ObtenerSituacionFinancieraAsync(DateOnly fechaCorte);
    /* Clasifica saldos históricos según mora. */
    Task<IReadOnlyList<AntiguedadSaldo>> ObtenerAntiguedadSaldosAsync(DateOnly fechaCorte);
    /* Calcula razones financieras del período. */
    Task<IReadOnlyList<IndicadorFinanciero>> ObtenerIndicadoresAsync(DateOnly desde, DateOnly hasta);
    /* Compara costos históricos del proveedor. */
    Task<IReadOnlyList<HistorialCompraProveedor>> ObtenerHistorialComprasProveedorAsync(int? proveedorId, DateOnly desde, DateOnly hasta);
}
