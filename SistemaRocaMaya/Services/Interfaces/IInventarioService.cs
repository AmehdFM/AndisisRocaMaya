using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define existencias, entradas disponibles y consumos mediante primeras entradas adquiridas.
Atributos:
Ninguno.
Métodos:
- ObtenerExistenciaAsync(int productoId): Consulta cantidad disponible del producto.
- ObtenerEntradasDisponiblesAsync(int productoId): Lista entradas disponibles por antigüedad.
- ValidarDisponibilidadAsync(int productoId, int cantidad): Verifica existencias suficientes y consistentes.
- RegistrarEntradaAsync(FacturaCompraDetalle detalle): Incorpora compra incrementando existencias disponibles.
- ConsumirPepsAsync(int productoId, int cantidad): Consume entradas antiguas disminuyendo existencias.
- ObtenerValorInventarioAsync(): Valoriza entradas disponibles según costos.
*/
public interface IInventarioService
{
    /* Consulta cantidad disponible del producto. */
    Task<int> ObtenerExistenciaAsync(int productoId);
    /* Lista entradas disponibles por antigüedad. */
    Task<IReadOnlyList<FacturaCompraDetalle>> ObtenerEntradasDisponiblesAsync(int productoId);
    /* Verifica existencias suficientes y consistentes. */
    Task ValidarDisponibilidadAsync(int productoId, int cantidad);
    /* Incorpora compra incrementando existencias disponibles. */
    Task RegistrarEntradaAsync(FacturaCompraDetalle detalle);
    /* Consume entradas antiguas disminuyendo existencias. */
    Task<IReadOnlyList<ConsumoPeps>> ConsumirPepsAsync(int productoId, int cantidad);
    /* Valoriza entradas disponibles según costos. */
    Task<decimal> ObtenerValorInventarioAsync();
}
