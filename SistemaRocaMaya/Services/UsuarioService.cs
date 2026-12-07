using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Administra usuarios, credenciales y estados de acceso al sistema empresarial.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- UsuarioService(AppDbContext context): Inicializa contexto para administrar usuarios.
- ObtenerTodosAsync(): Lista usuarios ordenados por nombre.
- ObtenerPorIdAsync(int usuarioId): Consulta usuarios mediante identificador único.
- CrearAsync(Usuario usuario, string contrasena): Registra usuarios nuevos previamente validados.
- ActualizarAsync(Usuario usuario): Actualiza datos registrados de usuarios.
- CambiarContrasenaAsync(int usuarioId, string nuevaContrasena): Actualiza contraseña mediante derivación criptográfica.
- CambiarEstadoAsync(int usuarioId, bool activo): Actualiza habilitación del usuario seleccionado.
- ValidarAsync(Usuario usuario): Valida datos obligatorios de usuarios.
*/
public class UsuarioService : IUsuarioService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para administrar usuarios. */
    public UsuarioService(AppDbContext context)
    {
        _context = context;
    }

    /* Lista usuarios ordenados por nombre. */
    public async Task<IReadOnlyList<Usuario>> ObtenerTodosAsync() =>
        await _context.Usuario.AsNoTracking().OrderBy(u => u.Nombre).ToListAsync();

    /* Consulta usuarios mediante identificador único. */
    public Task<Usuario?> ObtenerPorIdAsync(int usuarioId) =>
        _context.Usuario.AsNoTracking().SingleOrDefaultAsync(u => u.UsuarioID == usuarioId);

    /* Registra usuarios nuevos previamente validados. */
    public Task<Usuario> CrearAsync(Usuario usuario, string contrasena) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (usuario.UsuarioID != 0) throw new ArgumentException("El usuario ya tiene un identificador.");
            usuario.UsuarioCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                _context.Usuario.Select(e => e.UsuarioCodigo), CodigoRegistro.Usuario, DateOnly.FromDateTime(DateTime.Today));
            await ValidarAsync(usuario);
            if (ManagerCredentials.PasswordError(contrasena) is { } error) throw new ArgumentException(error);
            usuario.ContrasenaHash = SeguridadContrasena.CrearHash(contrasena);
            usuario.Activo ??= true;
            _context.Usuario.Add(usuario);
            return usuario;
        });

    /* Actualiza datos registrados de usuarios. */
    public async Task<Usuario> ActualizarAsync(Usuario usuario)
    {
        await ValidarAsync(usuario);
        var actual = await _context.Usuario.FindAsync(usuario.UsuarioID)
            ?? throw new InvalidOperationException("Usuario no encontrado.");
        actual.UsuarioCodigo = usuario.UsuarioCodigo;
        actual.Nombre = usuario.Nombre;
        actual.NombreUsuario = usuario.NombreUsuario;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Actualiza contraseña mediante derivación criptográfica. */
    public async Task CambiarContrasenaAsync(int usuarioId, string nuevaContrasena)
    {
        if (ManagerCredentials.PasswordError(nuevaContrasena) is { } error) throw new ArgumentException(error);
        var hash = SeguridadContrasena.CrearHash(nuevaContrasena);
        var usuario = await _context.Usuario.FindAsync(usuarioId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");
        usuario.ContrasenaHash = hash;
        await _context.SaveChangesAsync();
    }

    /* Actualiza habilitación del usuario seleccionado. */
    public async Task CambiarEstadoAsync(int usuarioId, bool activo)
    {
        var usuario = await _context.Usuario.FindAsync(usuarioId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");
        usuario.Activo = activo;
        await _context.SaveChangesAsync();
    }

    /* Valida datos obligatorios de usuarios. */
    private async Task ValidarAsync(Usuario usuario)
    {
        usuario.Nombre = usuario.Nombre?.Trim();
        usuario.NombreUsuario = usuario.NombreUsuario?.Trim();
        usuario.UsuarioCodigo = usuario.UsuarioCodigo?.Trim();
        if (string.IsNullOrWhiteSpace(usuario.Nombre) || string.IsNullOrWhiteSpace(usuario.NombreUsuario)
            || string.IsNullOrWhiteSpace(usuario.UsuarioCodigo))
            throw new ArgumentException("El nombre, usuario y código son obligatorios.");
        if (CustomerFields.NameError(usuario.Nombre) is { } nameError) throw new ArgumentException(nameError);
        if (usuario.NombreUsuario.Length > CustomerFields.NameLimit)
            throw new ArgumentException($"El nombre de usuario admite hasta {CustomerFields.NameLimit} caracteres.");

        var nombre = usuario.NombreUsuario.ToLowerInvariant();
        if (await _context.Usuario.AnyAsync(u => u.UsuarioID != usuario.UsuarioID &&
            ((u.NombreUsuario ?? "").ToLower() == nombre || u.UsuarioCodigo == usuario.UsuarioCodigo)))
            throw new InvalidOperationException("El nombre de usuario o código ya está registrado.");
    }
}
