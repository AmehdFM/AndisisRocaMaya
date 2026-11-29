using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define proveedores registrados y valida sus códigos comerciales únicos obligatorios.
Atributos:
Ninguno.
Métodos:
- ObtenerTodosAsync(): Lista proveedores ordenados por nombre.
- ObtenerPorIdAsync(int proveedorId): Consulta proveedores mediante identificador único.
- BuscarAsync(string texto): Busca proveedores por texto coincidente.
- CrearAsync(Proveedor proveedor): Registra proveedores nuevos previamente validados.
- ActualizarAsync(Proveedor proveedor): Actualiza datos registrados de proveedores.
*/
public interface IProveedorService
{
    /* Lista proveedores ordenados por nombre. */
    Task<IReadOnlyList<Proveedor>> ObtenerTodosAsync();
    /* Consulta proveedores mediante identificador único. */
    Task<Proveedor?> ObtenerPorIdAsync(int proveedorId);
    /* Busca proveedores por texto coincidente. */
    Task<IReadOnlyList<Proveedor>> BuscarAsync(string texto);
    /* Registra proveedores nuevos previamente validados. */
    Task<Proveedor> CrearAsync(Proveedor proveedor);
    /* Actualiza datos registrados de proveedores. */
    Task<Proveedor> ActualizarAsync(Proveedor proveedor);
}
