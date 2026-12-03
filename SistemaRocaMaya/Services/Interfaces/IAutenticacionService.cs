using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define sesiones administrativas y acceso mediante códigos seguros para empleados.
Atributos:
- UsuarioActual: Usuario autenticado en sesión vigente.
- EsModoEmpleado: Indica acceso mediante código empleado.
Métodos:
- IniciarSesionAsync(string nombreUsuario, string contrasena): Valida credenciales y establece sesión.
- IniciarSesionEmpleadoAsync(string codigo): Verifica código habilitando acceso empleado.
- CerrarSesion(): Limpia usuario y modalidad empleada.
- ValidarCodigoAutorizacionAsync(string codigo): Comprueba código autorizador de operaciones.
*/
public interface IAutenticacionService
{
    Usuario? UsuarioActual { get; }
    bool EsModoEmpleado { get; }
    /* Valida credenciales y establece sesión. */
    Task<ResultadoAccesoGerencia> IniciarSesionAsync(string nombreUsuario, string contrasena);
    /* Verifica código habilitando acceso empleado. */
    Task<bool> IniciarSesionEmpleadoAsync(string codigo);
    /* Limpia usuario y modalidad empleada. */
    void CerrarSesion();
    /* Comprueba código autorizador de operaciones. */
    Task<bool> ValidarCodigoAutorizacionAsync(string codigo);
}

public enum ResultadoAccesoGerencia
{
    UsuarioNoExiste,
    ContraseñaIncorrecta,
    Autenticado
}
