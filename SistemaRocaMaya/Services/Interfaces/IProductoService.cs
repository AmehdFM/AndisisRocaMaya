using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define productos, precios comerciales y validaciones del catálogo empresarial disponible.
Atributos:
Ninguno.
Métodos:
- ObtenerTodosAsync(): Lista productos ordenados por nombre.
- ObtenerPorIdAsync(int productoId): Consulta productos mediante identificador único.
- BuscarAsync(string texto): Busca productos por texto coincidente.
- CrearAsync(Producto producto, string costoTexto, string precioTexto): Registra productos nuevos previamente validados.
- ActualizarAsync(Producto producto): Actualiza datos registrados de productos.
- CambiarPrecioVentaAsync(int productoId, decimal precio): Actualiza precio comercial previamente validado.
*/
public interface IProductoService
{
    /* Lista productos ordenados por nombre. */
    Task<IReadOnlyList<Producto>> ObtenerTodosAsync();
    /* Consulta productos mediante identificador único. */
    Task<Producto?> ObtenerPorIdAsync(int productoId);
    /* Busca productos por texto coincidente. */
    Task<IReadOnlyList<Producto>> BuscarAsync(string texto);
    /* Registra productos nuevos previamente validados. */
    Task<Producto> CrearAsync(Producto producto, string costoTexto, string precioTexto);
    /* Actualiza datos registrados de productos. */
    Task<Producto> ActualizarAsync(Producto producto);
    /* Actualiza precio comercial previamente validado. */
    Task CambiarPrecioVentaAsync(int productoId, decimal precio);
}
