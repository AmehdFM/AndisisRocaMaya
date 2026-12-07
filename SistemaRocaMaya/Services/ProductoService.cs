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
- CrearAsync: Registra productos y, cuando no tienen proveedor, sus importes iniciales.
- ActualizarAsync(Producto producto): Actualiza datos registrados de productos.
- CambiarPrecioVentaAsync(int productoId, decimal precio): Actualiza precio comercial previamente validado.
- Validar(Producto producto): Valida datos obligatorios de productos.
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
        int? id = int.TryParse(busqueda, NumberStyles.None, CultureInfo.InvariantCulture, out var codigo)
            ? codigo : null;
        return await _context.Producto.AsNoTracking()
            .Where(e => e.ProductoID == id || (e.Nombre ?? "").ToLower().Contains(busqueda)
                || (e.ProductoCodigo ?? "").ToLower().Contains(busqueda))
            .OrderByDescending(e => e.ProductoID == id).ThenBy(e => e.Nombre).ToListAsync();
    }

    internal static bool CoincideConBusqueda(Producto producto, string busqueda) =>
        busqueda.Length == 0 ||
        (int.TryParse(busqueda, NumberStyles.None, CultureInfo.InvariantCulture, out var id) && producto.ProductoID == id) ||
        producto.Nombre?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) == true ||
        producto.ProductoCodigo?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) == true;

    /* Registra un producto con importes iniciales solo si no tiene proveedor. */
    public Task<Producto> CrearAsync(Producto producto, string costoTexto, string precioTexto) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (producto.ProductoID != 0) throw new ArgumentException("El registro ya tiene un identificador.");
            var nombre = producto.Nombre?.Trim();
            if (CustomerFields.NameError(nombre) is { } nameError)
                throw new ProductFieldException(nameof(Producto.Nombre), nameError);

            var nombres = await _context.Producto.Select(item => item.Nombre).ToListAsync();
            if (nombres.Any(item => string.Equals(item?.Trim(), nombre, StringComparison.OrdinalIgnoreCase)))
                throw new ProductFieldException(nameof(Producto.Nombre), "Este nombre ya está registrado");

            decimal? costoInicial = null;
            decimal? precioInicial = null;
            if (producto.ProveedorID is null)
            {
                if (string.IsNullOrWhiteSpace(costoTexto))
                    throw new ProductFieldException(nameof(Producto.Costo), "Ingrese costo de compra");
                if (!TryParseAmount(costoTexto, out var costo))
                    throw new ProductFieldException(nameof(Producto.Costo), "ingresar costo valido ejm. 30.00");

                if (string.IsNullOrWhiteSpace(precioTexto))
                    throw new ProductFieldException(nameof(Producto.PrecioVenta), "Ingrese precio de venta");
                if (!TryParseAmount(precioTexto, out var precio) || precio <= 0)
                    throw new ProductFieldException(nameof(Producto.PrecioVenta), "ingresar precio valido ejm 50.00");
                if (costo > precio)
                    throw new ProductFieldException(nameof(Producto.PrecioVenta), SalePriceBelowCost);
                costoInicial = costo;
                precioInicial = precio;
            }

            producto.Nombre = nombre;
            producto.ProductoCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                _context.Producto.Select(e => e.ProductoCodigo), CodigoRegistro.Producto, DateOnly.FromDateTime(DateTime.Today));
            producto.Costo = costoInicial;
            producto.PrecioVenta = precioInicial;
            producto.Cantidad = 0;
            _context.Producto.Add(producto);
            return producto;
        });

    internal static bool IsAmountInput(string text) => Regex.IsMatch(text, @"^[0-9]*(?:\.[0-9]{0,2})?\z");

    internal static bool TryParseAmount(string text, out decimal amount)
    {
        amount = 0m;
        return IsAmountInput(text) && decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
    }

    internal const string SalePriceBelowCost = "Ingrese un precio de venta mayor";

    /* Actualiza datos registrados de productos. */
    public async Task<Producto> ActualizarAsync(Producto producto)
    {
        producto.Nombre = producto.Nombre?.Trim();
        var actual = await _context.Producto.FindAsync(producto.ProductoID)
            ?? throw new InvalidOperationException("Producto no encontrado.");
        Validar(producto, actual.PrecioVenta.HasValue);
        if (producto.Costo != actual.Costo && producto.Costo is decimal costo &&
            (costo < 0 || decimal.Round(costo, 2) != costo))
            throw new ArgumentException("El costo de compra debe ser positivo o cero y tener hasta dos decimales.");
        actual.Nombre = producto.Nombre;
        actual.Costo = producto.Costo;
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
        if (precio < producto.Costo) throw new ArgumentException(SalePriceBelowCost);
        producto.PrecioVenta = precio;
        await _context.SaveChangesAsync();
    }

    /* Valida datos obligatorios de productos. */
    private static void Validar(Producto producto, bool requierePrecio)
    {
        if (CustomerFields.NameError(producto.Nombre) is { } nameError)
            throw new ArgumentException(nameError);
        var precio = producto.PrecioVenta;
        if (precio is <= 0 || (requierePrecio && precio is null))
            throw new ArgumentException("El precio de venta debe ser mayor que cero.");
        if (precio is decimal importe && decimal.Round(importe, 2) != importe)
            throw new ArgumentException("El precio debe tener hasta dos decimales.");
        if (precio < producto.Costo) throw new ArgumentException(SalePriceBelowCost);
    }
}
