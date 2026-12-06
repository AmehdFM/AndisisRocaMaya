using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Administra parámetros empresariales, permisos operativos y códigos seguros de acceso.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- ConfiguracionService(AppDbContext context): Inicializa contexto para configurar empresa.
- ObtenerAsync(): Consulta configuración empresarial actualmente registrada.
- ActualizarAsync(Configuracion configuracion): Guarda parámetros empresariales previamente validados.
- CambiarCodigoAccesoEmpleadoAsync(string codigo): Actualiza código seguro para empleados.
- CambiarCodigoAutorizacionAsync(string codigo): Actualiza código seguro de autorización.
*/
public class ConfiguracionService : IConfiguracionService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para configurar empresa. */
    public ConfiguracionService(AppDbContext context)
    {
        _context = context;
    }

    /* Consulta configuración empresarial actualmente registrada. */
    public Task<Configuracion?> ObtenerAsync() =>
        _context.Configuracion.AsNoTracking().SingleOrDefaultAsync();

    /* Guarda parámetros empresariales previamente validados. */
    public async Task<Configuracion> ActualizarAsync(Configuracion configuracion)
    {
        if (string.IsNullOrWhiteSpace(configuracion.NombreEmpresa))
            throw new ArgumentException("El nombre de la empresa es obligatorio.");
        var rtnError = CustomerFields.IdentificationError(configuracion.RTN, isCompany: true, requireRtn: false);
        if (rtnError is not null) throw new ArgumentException(rtnError);
        if (configuracion.PorcentajeISV is null or < 0 or > 100)
            throw new ArgumentException("El porcentaje de ISV debe estar entre cero y cien.");
        if (configuracion.TipoPeriodoContable is not TipoPeriodoContable tipo || !Enum.IsDefined(tipo))
            throw new ArgumentException("Selecciona un tipo de período válido.");

        var actual = await _context.Configuracion.SingleOrDefaultAsync();
        if (actual is null)
        {
            actual = new Configuracion();
            _context.Configuracion.Add(actual);
        }

        actual.NombreEmpresa = configuracion.NombreEmpresa.Trim();
        actual.RTN = configuracion.RTN?.Trim();
        actual.Telefono = configuracion.Telefono?.Trim();
        actual.Direccion = configuracion.Direccion?.Trim();
        actual.PorcentajeISV = configuracion.PorcentajeISV;
        actual.TipoPeriodoContable = configuracion.TipoPeriodoContable;
        actual.PermitirEmpleadoAbrirCaja = configuracion.PermitirEmpleadoAbrirCaja ?? false;
        actual.PermitirEmpleadoCobrarCredito = configuracion.PermitirEmpleadoCobrarCredito ?? false;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Actualiza código seguro para empleados. */
    public async Task CambiarCodigoAccesoEmpleadoAsync(string codigo)
    {
        if (!AutenticacionService.IsValidNumericCode(codigo))
            throw new ArgumentException($"El código de empleado debe tener entre 1 y {AutenticacionService.MaxEmployeeCodeLength} dígitos.");
        var hash = SeguridadContrasena.CrearHash(codigo);
        var configuracion = await _context.Configuracion.SingleOrDefaultAsync()
            ?? throw new InvalidOperationException("Primero registra la configuración de la empresa.");
        configuracion.CodigoAccesoEmpleadoHash = hash;
        await _context.SaveChangesAsync();
    }

    /* Actualiza código seguro de autorización. */
    public async Task CambiarCodigoAutorizacionAsync(string codigo)
    {
        if (!AutenticacionService.IsValidNumericCode(codigo))
            throw new ArgumentException($"El código de autorización debe tener entre 1 y {AutenticacionService.MaxEmployeeCodeLength} dígitos.");
        var hash = SeguridadContrasena.CrearHash(codigo);
        var configuracion = await _context.Configuracion.SingleOrDefaultAsync()
            ?? throw new InvalidOperationException("Primero registra la configuración de la empresa.");
        configuracion.CodigoAutorizacionOperacionHash = hash;
        await _context.SaveChangesAsync();
    }
}
