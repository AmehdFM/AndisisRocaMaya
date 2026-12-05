using System.Globalization;
using System.Text.RegularExpressions;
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
- CrearAsync: Registra productos nuevos con su costo inicial.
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

    /* Registra un producto y su costo inicial. */
    public Task<Producto> CrearAsync(Producto producto, string costoTexto, string precioTexto) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (producto.ProductoID != 0) throw new ArgumentException("El registro ya tiene un identificador.");
            var nombre = producto.Nombre?.Trim();
            if (string.IsNullOrEmpty(nombre))
                throw new ProductFieldException(nameof(Producto.Nombre), "Ingrese el producto");

            var nombres = await _context.Producto.Select(item => item.Nombre).ToListAsync();
            if (nombres.Any(item => string.Equals(item?.Trim(), nombre, StringComparison.OrdinalIgnoreCase)))
                throw new ProductFieldException(nameof(Producto.Nombre), "Este nombre ya está registrado");

            var codigo = $"PROD-{Guid.NewGuid():N}";
            if (await _context.Producto.AnyAsync(item => item.ProductoCodigo == codigo))
                throw new ProductFieldException(nameof(Producto.ProductoCodigo), "Este código ya existe");

            if (string.IsNullOrWhiteSpace(costoTexto))
                throw new ProductFieldException(nameof(Producto.Costo), "Ingrese costo de compra");
            if (!TryParseAmount(costoTexto, out var costo))
                throw new ProductFieldException(nameof(Producto.Costo), "ingresar costo valido ejm. 30.00");

            if (string.IsNullOrWhiteSpace(precioTexto))
                throw new ProductFieldException(nameof(Producto.PrecioVenta), "Ingrese precio de venta");
            if (!TryParseAmount(precioTexto, out var precio) || precio <= 0)
                throw new ProductFieldException(nameof(Producto.PrecioVenta), "ingresar precio valido ejm 50.00");
            if (costo > precio)
                throw new ProductFieldException(nameof(Producto.PrecioVenta), "El precio debería ser mayor al costo");

            producto.Nombre = nombre;
            producto.ProductoCodigo = codigo;
            producto.Costo = costo;
            producto.PrecioVenta = precio;
            producto.Cantidad = 0;
            _context.Producto.Add(producto);
            return producto;
        });

    internal static bool TryParseAmount(string text, out decimal amount)
    {
        amount = 0m;
        text = text.Trim();
        if (!Regex.IsMatch(text, @"^[0-9]+(?:\.[0-9]+)?\z") ||
            !decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount))
            return false;

        amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        return true;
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
        actual.ProveedorID = producto.ProveedorID;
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
