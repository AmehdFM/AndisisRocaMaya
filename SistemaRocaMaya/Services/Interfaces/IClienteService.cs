using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define clientes registrados validando identificación, códigos y datos comerciales obligatorios.
Atributos:
Ninguno.
Métodos:
- ObtenerTodosAsync(): Lista clientes ordenados por nombre.
- ObtenerPorIdAsync(int clienteId): Consulta clientes mediante identificador único.
- BuscarAsync(string texto): Busca clientes por texto coincidente.
- CrearAsync(Cliente cliente): Registra clientes nuevos previamente validados.
- ActualizarAsync(Cliente cliente): Actualiza datos registrados de clientes.
*/
public interface IClienteService
{
    /* Lista clientes ordenados por nombre. */
    Task<IReadOnlyList<Cliente>> ObtenerTodosAsync();
    /* Consulta clientes mediante identificador único. */
    Task<Cliente?> ObtenerPorIdAsync(int clienteId);
    /* Busca clientes por texto coincidente. */
    Task<IReadOnlyList<Cliente>> BuscarAsync(string texto);
    /* Registra clientes nuevos previamente validados. */
    Task<Cliente> CrearAsync(Cliente cliente);
    /* Actualiza datos registrados de clientes. */
    Task<Cliente> ActualizarAsync(Cliente cliente);
}
