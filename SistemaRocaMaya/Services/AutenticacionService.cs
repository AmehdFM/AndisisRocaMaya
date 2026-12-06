using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Gestiona sesiones administrativas y acceso mediante códigos seguros para empleados.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
- UsuarioActual: Usuario autenticado en sesión vigente.
- EsModoEmpleado: Indica acceso mediante código empleado.
Métodos:
- AutenticacionService(AppDbContext context): Inicializa contexto para autenticar usuarios.
- IniciarSesionAsync(string nombreUsuario, string contrasena): Valida credenciales y establece sesión.
- IniciarSesionEmpleadoAsync(string codigo): Verifica código habilitando acceso empleado.
- CerrarSesion(): Limpia usuario y modalidad empleada.
- ValidarCodigoAutorizacionAsync(string codigo): Comprueba código autorizador de operaciones.
*/
public class AutenticacionService : IAutenticacionService
{
    private readonly AppDbContext _context;

    public Usuario? UsuarioActual { get; private set; }
    public bool EsModoEmpleado { get; private set; }

    /* Inicializa contexto para autenticar usuarios. */
    public AutenticacionService(AppDbContext context)
    {
        _context = context;
    }

    /* Valida credenciales y establece sesión. */
    public async Task<ResultadoAccesoGerencia> IniciarSesionAsync(string nombreUsuario, string contrasena)
    {
        CerrarSesion();
        if (string.IsNullOrWhiteSpace(nombreUsuario))
            return ResultadoAccesoGerencia.UsuarioNoExiste;

        var usuario = await _context.Usuario.AsNoTracking().SingleOrDefaultAsync(u =>
            u.Activo == true && u.NombreUsuario == nombreUsuario);
        if (usuario is null) return ResultadoAccesoGerencia.UsuarioNoExiste;
        if (!SeguridadContrasena.Verificar(contrasena, usuario.ContrasenaHash))
            return ResultadoAccesoGerencia.ContraseñaIncorrecta;

        UsuarioActual = usuario;
        return ResultadoAccesoGerencia.Autenticado;
    }

    /* Verifica código habilitando acceso empleado. */
    public async Task<bool> IniciarSesionEmpleadoAsync(string codigo)
    {
        CerrarSesion();
        if (!IsValidNumericCode(codigo)) return false;

        var configuracion = await _context.Configuracion.AsNoTracking().SingleOrDefaultAsync();
        EsModoEmpleado = SeguridadContrasena.Verificar(codigo, configuracion?.CodigoAccesoEmpleadoHash);
        return EsModoEmpleado;
    }

    internal const int MaxEmployeeCodeLength = 4;

    internal static bool IsValidNumericCode(string code) =>
        code.Length is > 0 and <= MaxEmployeeCodeLength && ContainsOnlyEmployeeCodeDigits(code);

    internal static bool ContainsOnlyEmployeeCodeDigits(string code) =>
        code.All(character => character is >= '0' and <= '9');

    /* Limpia usuario y modalidad empleada. */
    public void CerrarSesion()
    {
        UsuarioActual = null;
        EsModoEmpleado = false;
    }

    /* Comprueba código autorizador de operaciones. */
    public async Task<bool> ValidarCodigoAutorizacionAsync(string codigo)
    {
        var configuracion = await _context.Configuracion.AsNoTracking().SingleOrDefaultAsync();
        return SeguridadContrasena.Verificar(codigo, configuracion?.CodigoAutorizacionOperacionHash);
    }
}
