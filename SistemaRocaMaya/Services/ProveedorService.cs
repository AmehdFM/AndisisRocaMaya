using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Gestiona proveedores registrados y valida sus códigos comerciales únicos obligatorios.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- ProveedorService(AppDbContext context): Inicializa contexto para administrar proveedores.
- ObtenerTodosAsync(): Lista proveedores ordenados por nombre.
- ObtenerPorIdAsync(int proveedorId): Consulta proveedores mediante identificador único.
- BuscarAsync(string texto): Busca proveedores por texto coincidente.
- CrearAsync(Proveedor proveedor): Registra proveedores nuevos previamente validados.
- ActualizarAsync(Proveedor proveedor): Actualiza datos registrados de proveedores.
- ValidarAsync(Proveedor proveedor): Valida datos obligatorios de proveedores.
*/
public class ProveedorService : IProveedorService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para administrar proveedores. */
    public ProveedorService(AppDbContext context)
    {
        _context = context;
    }

    /* Lista proveedores ordenados por nombre. */
    public async Task<IReadOnlyList<Proveedor>> ObtenerTodosAsync() =>
        await _context.Proveedor.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();

    /* Consulta proveedores mediante identificador único. */
    public Task<Proveedor?> ObtenerPorIdAsync(int proveedorId) =>
        _context.Proveedor.AsNoTracking().SingleOrDefaultAsync(e => e.ProveedorID == proveedorId);

    /* Busca proveedores por texto coincidente. */
    public async Task<IReadOnlyList<Proveedor>> BuscarAsync(string texto)
    {
        var busqueda = (texto ?? "").Trim().ToLowerInvariant();
        int? id = int.TryParse(busqueda, out var codigo) ? codigo : null;
        return await _context.Proveedor.AsNoTracking()
            .Where(e => e.ProveedorID == id || (e.Nombre ?? "").ToLower().Contains(busqueda)
                || (e.ProveedorCodigo ?? "").ToLower().Contains(busqueda)
                || (e.RTN ?? "").ToLower().Contains(busqueda)
                || (e.Telefono ?? "").Contains(busqueda)
                || (e.Correo ?? "").ToLower().Contains(busqueda))
            .OrderByDescending(e => e.ProveedorID == id).ThenBy(e => e.Nombre).ToListAsync();
    }

    internal static bool CoincideConBusqueda(Proveedor proveedor, string texto) =>
        texto.Length == 0 ||
        (int.TryParse(texto, out var id) && proveedor.ProveedorID == id) ||
        proveedor.Nombre?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        proveedor.ProveedorCodigo?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        proveedor.RTN?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        proveedor.Telefono?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        proveedor.Correo?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true;

    /* Registra proveedores nuevos previamente validados. */
    public Task<Proveedor> CrearAsync(Proveedor proveedor) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (proveedor.ProveedorID != 0) throw new ArgumentException("El registro ya tiene un identificador.");
            proveedor.Nombre = proveedor.Nombre?.Trim();
            proveedor.ProveedorCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                _context.Proveedor.Select(e => e.ProveedorCodigo), CodigoRegistro.Proveedor, DateOnly.FromDateTime(DateTime.Today));
            await ValidarAsync(proveedor);
            _context.Proveedor.Add(proveedor);
            return proveedor;
        });

    /* Actualiza datos registrados de proveedores. */
    public async Task<Proveedor> ActualizarAsync(Proveedor proveedor)
    {
        proveedor.Nombre = proveedor.Nombre?.Trim();
        proveedor.ProveedorCodigo = proveedor.ProveedorCodigo?.Trim();
        await ValidarAsync(proveedor);
        var actual = await _context.Proveedor.FindAsync(proveedor.ProveedorID)
            ?? throw new InvalidOperationException("Proveedor no encontrado.");
        actual.ProveedorCodigo = proveedor.ProveedorCodigo;
        actual.Nombre = proveedor.Nombre;
        actual.RTN = proveedor.RTN;
        actual.Telefono = proveedor.Telefono;
        actual.Correo = proveedor.Correo;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Valida datos obligatorios de proveedores. */
    private async Task ValidarAsync(Proveedor proveedor)
    {
        proveedor.Correo = proveedor.Correo?.Trim();
        var error = CustomerFields.NameError(proveedor.Nombre) ?? CustomerFields.PhoneError(proveedor.Telefono)
            ?? CustomerFields.IdentificationError(proveedor.RTN, isCompany: true, required: false) ?? EmailError(proveedor.Correo);
        if (error is not null) throw new ArgumentException(error);

        if (string.IsNullOrWhiteSpace(proveedor.ProveedorCodigo))
            throw new ArgumentException("El código es obligatorio.");
        if (await _context.Proveedor.AnyAsync(e => e.ProveedorID != proveedor.ProveedorID && e.ProveedorCodigo == proveedor.ProveedorCodigo))
            throw new InvalidOperationException("Ya existe un registro con ese código.");
    }

    internal static string? EmailError(string? value) => value?.Trim() is { Length: > 0 } correo && !EsCorreoValido(correo)
        ? "Ingrese un correo válido." : null;

    private static bool EsCorreoValido(string correo) => correo.Length <= 254 && !correo.Any(char.IsWhiteSpace) &&
        MailAddress.TryCreate(correo, out var direccion) && direccion.Address == correo &&
        direccion.User.Length <= 64 && !direccion.User.StartsWith('.') && !direccion.User.EndsWith('.') &&
        !direccion.User.Contains("..", StringComparison.Ordinal) && direccion.Host.Contains('.') &&
        !direccion.Host.EndsWith('.') && Uri.CheckHostName(direccion.Host) == UriHostNameType.Dns;
}
