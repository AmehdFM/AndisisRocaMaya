using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Gestiona clientes registrados validando identificación, códigos y datos comerciales obligatorios.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- ClienteService(AppDbContext context): Inicializa contexto para gestionar clientes.
- ObtenerTodosAsync(): Lista clientes ordenados por nombre.
- ObtenerPorIdAsync(int clienteId): Consulta clientes mediante identificador único.
- BuscarAsync(string texto): Busca clientes por texto coincidente.
- CrearAsync(Cliente cliente): Registra clientes nuevos previamente validados.
- ActualizarAsync(Cliente cliente): Actualiza datos registrados de clientes.
- ValidarAsync(Cliente cliente): Valida datos obligatorios de clientes.
*/
public class ClienteService : IClienteService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para gestionar clientes. */
    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    /* Lista clientes ordenados por nombre. */
    public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync() =>
        await _context.Cliente.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();

    /* Consulta clientes mediante identificador único. */
    public Task<Cliente?> ObtenerPorIdAsync(int clienteId) =>
        _context.Cliente.AsNoTracking().SingleOrDefaultAsync(e => e.ClienteID == clienteId);

    /* Busca clientes por texto coincidente. */
    public async Task<IReadOnlyList<Cliente>> BuscarAsync(string texto)
    {
        var busqueda = (texto ?? "").Trim().ToLowerInvariant();
        int? id = int.TryParse(busqueda, out var codigo) ? codigo : null;
        return await _context.Cliente.AsNoTracking()
            .Where(e => e.ClienteID == id || (e.Nombre ?? "").ToLower().Contains(busqueda)
                || (e.ClienteCodigo ?? "").ToLower().Contains(busqueda)
                || (e.Telefono ?? "").Contains(busqueda)
                || (e.Identificacion ?? "").ToLower().Contains(busqueda))
            .OrderByDescending(e => e.ClienteID == id).ThenBy(e => e.Nombre).ToListAsync();
    }

    internal static bool CoincideConBusqueda(Cliente cliente, string texto) =>
        texto.Length == 0 ||
        (int.TryParse(texto, out var id) && cliente.ClienteID == id) ||
        cliente.Nombre?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        cliente.Telefono?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        cliente.Identificacion?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true ||
        cliente.ClienteCodigo?.Contains(texto, StringComparison.OrdinalIgnoreCase) == true;

    /* Registra clientes nuevos previamente validados. */
    public Task<Cliente> CrearAsync(Cliente cliente) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (cliente.ClienteID != 0) throw new ArgumentException("El registro ya tiene un identificador.");
            cliente.Nombre = cliente.Nombre?.Trim();
            cliente.ClienteCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                _context.Cliente.Select(e => e.ClienteCodigo), CodigoRegistro.Cliente, DateOnly.FromDateTime(DateTime.Today));
            cliente.Identificacion = string.IsNullOrEmpty(cliente.Identificacion) ? null : cliente.Identificacion;
            await ValidarAsync(cliente);
            _context.Cliente.Add(cliente);
            return cliente;
        });

    /* Actualiza datos registrados de clientes. */
    public async Task<Cliente> ActualizarAsync(Cliente cliente)
    {
        cliente.Nombre = cliente.Nombre?.Trim();
        cliente.ClienteCodigo = cliente.ClienteCodigo?.Trim();
        cliente.Identificacion = string.IsNullOrEmpty(cliente.Identificacion) ? null : cliente.Identificacion;
        await ValidarAsync(cliente);
        var actual = await _context.Cliente.FindAsync(cliente.ClienteID)
            ?? throw new InvalidOperationException("Cliente no encontrado.");
        actual.ClienteCodigo = cliente.ClienteCodigo;
        actual.TipoCliente = cliente.TipoCliente;
        actual.Nombre = cliente.Nombre;
        actual.Identificacion = cliente.Identificacion;
        actual.Telefono = cliente.Telefono;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Valida datos obligatorios de clientes. */
    private async Task ValidarAsync(Cliente cliente)
    {
        if (cliente.TipoCliente is not TipoCliente tipo || !Enum.IsDefined(tipo))
            throw new ArgumentException("Selecciona un tipo de cliente válido.");
        var isCompany = tipo == TipoCliente.Empresa;
        var error = CustomerFields.NameError(cliente.Nombre, isCompany)
            ?? CustomerFields.PhoneError(cliente.Telefono)
            ?? CustomerFields.IdentificationError(cliente.Identificacion, isCompany);
        if (error is not null) throw new ArgumentException(error);

        if (cliente.Identificacion is not null && await _context.Cliente.AnyAsync(c =>
            c.ClienteID != cliente.ClienteID && c.Identificacion == cliente.Identificacion))
            throw new InvalidOperationException("Ya existe un cliente con esa identificación.");
        if (string.IsNullOrWhiteSpace(cliente.ClienteCodigo))
            throw new ArgumentException("El código es obligatorio.");
        if (await _context.Cliente.AnyAsync(e => e.ClienteID != cliente.ClienteID && e.ClienteCodigo == cliente.ClienteCodigo))
            throw new InvalidOperationException("Ya existe un registro con ese código.");
    }
}
