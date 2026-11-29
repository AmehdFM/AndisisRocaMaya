using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define usuarios, credenciales y estados de acceso al sistema empresarial.
Atributos:
Ninguno.
Métodos:
- ObtenerTodosAsync(): Lista usuarios ordenados por nombre.
- ObtenerPorIdAsync(int usuarioId): Consulta usuarios mediante identificador único.
- CrearAsync(Usuario usuario, string contrasena): Registra usuarios nuevos previamente validados.
- ActualizarAsync(Usuario usuario): Actualiza datos registrados de usuarios.
- CambiarContrasenaAsync(int usuarioId, string nuevaContrasena): Actualiza contraseña mediante derivación criptográfica.
- CambiarEstadoAsync(int usuarioId, bool activo): Actualiza habilitación del usuario seleccionado.
*/
public interface IUsuarioService
{
    /* Lista usuarios ordenados por nombre. */
    Task<IReadOnlyList<Usuario>> ObtenerTodosAsync();
    /* Consulta usuarios mediante identificador único. */
    Task<Usuario?> ObtenerPorIdAsync(int usuarioId);
    /* Registra usuarios nuevos previamente validados. */
    Task<Usuario> CrearAsync(Usuario usuario, string contrasena);
    /* Actualiza datos registrados de usuarios. */
    Task<Usuario> ActualizarAsync(Usuario usuario);
    /* Actualiza contraseña mediante derivación criptográfica. */
    Task CambiarContrasenaAsync(int usuarioId, string nuevaContrasena);
    /* Actualiza habilitación del usuario seleccionado. */
    Task CambiarEstadoAsync(int usuarioId, bool activo);
}
