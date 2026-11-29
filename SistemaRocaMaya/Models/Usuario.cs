namespace SistemaRocaMaya.Models;

/*
Representa usuarios autorizados mediante identificación, credenciales, nombre y estado operativo.
Atributos:
- UsuarioID: Identifica usuario mediante clave numérica.
- UsuarioCodigo: Almacena código identificador del registro.
- Nombre: Almacena nombre descriptivo del registro.
- NombreUsuario: Almacena identificador para iniciar sesión.
- ContrasenaHash: Conserva resumen criptográfico de contraseña.
- Activo: Indica disponibilidad operativa del usuario.
Métodos:
Ninguno.
*/
public class Usuario
{
    public int UsuarioID { get; set; }
    public string? UsuarioCodigo { get; set; }
    public string? Nombre { get; set; }
    public string? NombreUsuario { get; set; }
    public string? ContrasenaHash { get; set; }
    public bool? Activo { get; set; }
}
