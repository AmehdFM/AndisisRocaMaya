using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define apertura, movimientos y cierre conciliado del efectivo en caja.
Atributos:
Ninguno.
Métodos:
- ObtenerSesionAbiertaAsync(): Consulta sesión actualmente abierta existente.
- ObtenerSesionesAsync(DateOnly desde, DateOnly hasta): Lista sesiones dentro del período.
- AbrirAsync(decimal montoInicial): Abre caja validando fondo inicial.
- RegistrarMovimientoAsync(MovimientoCaja movimiento): Registra movimiento actualizando efectivo esperado.
- ObtenerMovimientosAsync(int sesionCajaId): Lista movimientos ordenados por sesión.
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
    Task<SesionCaja> AbrirAsync(decimal montoInicial);
    /* Registra movimiento actualizando efectivo esperado. */
    Task<MovimientoCaja> RegistrarMovimientoAsync(MovimientoCaja movimiento);
    /* Lista movimientos ordenados por sesión. */
    Task<IReadOnlyList<MovimientoCaja>> ObtenerMovimientosAsync(int sesionCajaId);
    /* Calcula efectivo inicial más movimientos. */
    Task<decimal> CalcularMontoEsperadoAsync(int sesionCajaId);
    /* Cierra caja conciliando efectivo contado. */
    Task<SesionCaja> CerrarAsync(int sesionCajaId, decimal montoRealContado);
}
