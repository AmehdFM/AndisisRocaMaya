using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define apertura, movimientos y cierre conciliado del efectivo en caja.
Atributos:
Ninguno.
Métodos:
- ObtenerSesionAbiertaAsync(): Consulta sesión actualmente abierta existente.
- ObtenerSesionesAsync(DateOnly desde, DateOnly hasta): Lista sesiones dentro del período.
- AbrirAsync: Abre caja validando fondo inicial y el saldo cuando corresponde.
- RegistrarMovimientoAsync: Registra movimientos y permite operaciones administrativas sin sesión abierta.
- ObtenerMovimientosAsync(int sesionCajaId, bool soloAbierta = false): Lista movimientos ordenados por sesión.
- CalcularMontoEsperadoAsync(int sesionCajaId): Calcula efectivo inicial más movimientos.
- CerrarAsync(int sesionCajaId, decimal montoRealContado): Cierra caja conciliando efectivo contado.
*/
public interface ICajaService
{
    /* Consulta sesión actualmente abierta existente. */
    Task<SesionCaja?> ObtenerSesionAbiertaAsync();
    /* Lista sesiones dentro del período. */
    Task<IReadOnlyList<SesionCaja>> ObtenerSesionesAsync(DateOnly desde, DateOnly hasta);
    /* Abre caja validando fondo inicial. */
    Task<decimal> ObtenerSaldoDisponibleAperturaAsync();
    Task<SesionCaja> AbrirAsync(decimal montoInicial, bool limitarAlSaldoContable = false);
    /* Exige caja abierta por defecto; gerencia puede conservar movimientos sin sesión. */
    Task<MovimientoCaja> RegistrarMovimientoAsync(MovimientoCaja movimiento, bool requiereCajaAbierta = true);
    /* Lista movimientos ordenados por sesión. */
    Task<IReadOnlyList<MovimientoCaja>> ObtenerMovimientosAsync(int sesionCajaId, bool soloAbierta = false);
    /* Calcula efectivo inicial más movimientos. */
    Task<decimal> CalcularMontoEsperadoAsync(int sesionCajaId);
    /* Cierra caja conciliando efectivo contado. */
    Task<ResumenCierreCaja> ObtenerResumenCierreAsync(int sesionCajaId);
    Task<SesionCaja> CerrarAsync(int sesionCajaId, decimal montoRealContado, ResumenCierreCaja? resumenConfirmado = null);
}
