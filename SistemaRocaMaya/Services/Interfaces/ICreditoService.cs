using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define créditos comerciales, abonos, saldos pendientes y estados de vencimiento.
Atributos:
Ninguno.
Métodos:
- ObtenerPorIdAsync(int creditoId): Consulta créditos mediante identificador único.
- ObtenerPorClienteAsync(int clienteId): Lista créditos asociados al cliente.
- ObtenerPendientesAsync(): Lista créditos con saldos pendientes.
- ObtenerAbonosAsync(int creditoId): Lista abonos cronológicos del crédito.
- ObtenerSaldoClienteAsync(int clienteId): Suma capital e intereses pendientes.
- CrearAsync(Credito credito): Crea crédito asociado a venta.
- RegistrarAbonoAsync: Aplica abonos y permite a gerencia registrarlos sin caja abierta.
- ActualizarEstadosAsync(DateOnly fechaCorte): Actualiza estados crediticios según vencimiento.
*/
public interface ICreditoService
{
    /* Consulta créditos mediante identificador único. */
    Task<Credito?> ObtenerPorIdAsync(int creditoId);
    /* Lista créditos asociados al cliente. */
    Task<IReadOnlyList<Credito>> ObtenerPorClienteAsync(int clienteId);
    /* Lista créditos con saldos pendientes. */
    Task<IReadOnlyList<Credito>> ObtenerPendientesAsync();
    /* Lista abonos cronológicos del crédito. */
    Task<IReadOnlyList<AbonoCredito>> ObtenerAbonosAsync(int creditoId);
    /* Suma capital e intereses pendientes. */
    Task<decimal> ObtenerSaldoClienteAsync(int clienteId);
    /* Crea crédito asociado a venta. */
    Task<Credito> CrearAsync(Credito credito);
    /* Aplica abono priorizando intereses pendientes. */
    Task<AbonoCredito> RegistrarAbonoAsync(int creditoId, decimal monto, bool requiereCajaAbierta = true);
    /* Actualiza estados crediticios según vencimiento. */
    Task ActualizarEstadosAsync(DateOnly fechaCorte);
}
