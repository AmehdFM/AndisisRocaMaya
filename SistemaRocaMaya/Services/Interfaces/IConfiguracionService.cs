using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Interfaces;

/*
Define parámetros empresariales, permisos operativos y códigos seguros de acceso.
Atributos:
Ninguno.
Métodos:
- ObtenerAsync(): Consulta configuración empresarial actualmente registrada.
- ActualizarAsync(Configuracion configuracion): Guarda parámetros empresariales previamente validados.
- CambiarCodigoAccesoEmpleadoAsync(string codigo): Actualiza código seguro para empleados.
- CambiarCodigoAutorizacionAsync(string codigo): Actualiza código seguro de autorización.
*/
public interface IConfiguracionService
{
    /* Consulta configuración empresarial actualmente registrada. */
    Task<Configuracion?> ObtenerAsync();
    /* Guarda parámetros empresariales previamente validados. */
    Task<Configuracion> ActualizarAsync(Configuracion configuracion);
    /* Actualiza código seguro para empleados. */
    Task CambiarCodigoAccesoEmpleadoAsync(string codigo);
    /* Actualiza código seguro de autorización. */
    Task CambiarCodigoAutorizacionAsync(string codigo);
}
