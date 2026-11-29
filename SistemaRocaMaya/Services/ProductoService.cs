using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Administra productos, precios comerciales y validaciones del catálogo empresarial disponible.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- ProductoService(AppDbContext context): Inicializa contexto para administrar productos.
- ObtenerTodosAsync(): Lista productos ordenados por nombre.
- ObtenerPorIdAsync(int productoId): Consulta productos mediante identificador único.
- BuscarAsync(string texto): Busca productos por texto coincidente.
- CrearAsync(Producto producto): Registra productos nuevos previamente validados.
- ActualizarAsync(Producto producto): Actualiza datos registrados de productos.
- CambiarPrecioVentaAsync(int productoId, decimal precio): Actualiza precio comercial previamente validado.
- ValidarAsync(Producto producto): Valida datos obligatorios de productos.
*/
public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para administrar productos. */
    public ProductoService(AppDbContext context)
    {
        _context = context;
    }

    /* Lista productos ordenados por nombre. */
    public async Task<IReadOnlyList<Producto>> ObtenerTodosAsync() =>
        await _context.Producto.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();

    /* Consulta productos mediante identificador único. */
    public Task<Producto?> ObtenerPorIdAsync(int productoId) =>
        _context.Producto.AsNoTracking().SingleOrDefaultAsync(e => e.ProductoID == productoId);

    /* Busca productos por texto coincidente. */
    public async Task<IReadOnlyList<Producto>> BuscarAsync(string texto)
    {
        var busqueda = (texto ?? "").Trim().ToLowerInvariant();
        return await _context.Producto.AsNoTracking()
            .Where(e => (e.Nombre ?? "").ToLower().Contains(busqueda)
                || (e.ProductoCodigo ?? "").ToLower().Contains(busqueda))
            .OrderBy(e => e.Nombre).ToListAsync();
    }

    /* Registra productos nuevos previamente validados. */
    public async Task<Producto> CrearAsync(Producto producto)
    {
        if (producto.ProductoID != 0) throw new ArgumentException("El registro ya tiene un identificador.");
        producto.Nombre = producto.Nombre?.Trim();
        producto.ProductoCodigo = string.IsNullOrWhiteSpace(producto.ProductoCodigo)
            ? $"PROD-{Guid.NewGuid():N}" : producto.ProductoCodigo.Trim();
        await ValidarAsync(producto);
        if (producto.Cantidad.GetValueOrDefault() != 0 || producto.Costo.GetValueOrDefault() != 0)
            throw new ArgumentException("Registra las existencias y costos mediante una compra.");
        producto.Cantidad = 0;
        producto.Costo = 0m;
        _context.Producto.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    /* Actualiza datos registrados de productos. */
    public async Task<Producto> ActualizarAsync(Producto producto)
    {
        producto.Nombre = producto.Nombre?.Trim();
        producto.ProductoCodigo = producto.ProductoCodigo?.Trim();
        await ValidarAsync(producto);
        var actual = await _context.Producto.FindAsync(producto.ProductoID)
            ?? throw new InvalidOperationException("Producto no encontrado.");
        actual.ProductoCodigo = producto.ProductoCodigo;
        actual.Nombre = producto.Nombre;
        actual.PrecioVenta = producto.PrecioVenta;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Actualiza precio comercial previamente validado. */
    public async Task CambiarPrecioVentaAsync(int productoId, decimal precio)
    {
        if (precio <= 0 || decimal.Round(precio, 2) != precio)
            throw new ArgumentException("El precio debe ser positivo y tener hasta dos decimales.");
        var producto = await _context.Producto.FindAsync(productoId)
            ?? throw new InvalidOperationException("Producto no encontrado.");
        producto.PrecioVenta = precio;
        await _context.SaveChangesAsync();
    }

    /* Valida datos obligatorios de productos. */
    private async Task ValidarAsync(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre) || producto.PrecioVenta is null or <= 0)
            throw new ArgumentException("El nombre y un precio de venta mayor que cero son obligatorios.");
        if (decimal.Round(producto.PrecioVenta.Value, 2) != producto.PrecioVenta)
            throw new ArgumentException("El precio debe tener hasta dos decimales.");
        if (string.IsNullOrWhiteSpace(producto.ProductoCodigo))
            throw new ArgumentException("El código es obligatorio.");
        if (await _context.Producto.AnyAsync(e => e.ProductoID != producto.ProductoID && e.ProductoCodigo == producto.ProductoCodigo))
            throw new InvalidOperationException("Ya existe un registro con ese código.");
    }
}
