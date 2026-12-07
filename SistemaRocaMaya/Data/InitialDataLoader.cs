using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.Data;

/*
Carga configuración, cuentas, administrador y período contable mediante transacciones controladas.
Atributos:
Ninguno.
Métodos:
- LoadAsync: Carga datos iniciales mediante transacción.
- LoadConfigurationAsync: Crea configuración inicial cuando falta.
- LoadAdministratorAsync: Crea administrador cuando faltan usuarios.
- LoadAccountsAsync: Completa el catálogo de cuentas operativas.
- LoadCurrentPeriodAsync: Crea período actual sin superposiciones.
*/
public static class InitialDataLoader
{
    /* Carga datos iniciales mediante transacción. */
    public static async Task LoadAsync(AppDbContext context)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        try
        {
            var configuration = await LoadConfigurationAsync(context);
            await LoadAccountsAsync(context);
            await LoadAdministratorAsync(context);
            await LoadCurrentPeriodAsync(context, configuration);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            context.ChangeTracker.Clear();
        }
        catch
        {
            await transaction.RollbackAsync();
            context.ChangeTracker.Clear();
            throw;
        }
    }

    /* Crea configuración inicial cuando falta. */
    private static async Task<Configuracion> LoadConfigurationAsync(AppDbContext context)
    {
        var configuration = await context.Configuracion.SingleOrDefaultAsync();
        if (configuration is not null) return configuration;

        configuration = new Configuracion
        {
            NombreEmpresa = "Consul Farma Roca Maya",
            RTN = "",
            Telefono = "",
            Direccion = "",
            PorcentajeISV = 0m,
            TipoPeriodoContable = TipoPeriodoContable.Mensual,
            CodigoAccesoEmpleadoHash = SeguridadContrasena.CrearHash("0000"),
            PermitirEmpleadoAbrirCaja = false,
            PermitirEmpleadoCobrarCredito = false,
            CodigoAutorizacionOperacionHash = SeguridadContrasena.CrearHash("1234")
        };
        context.Configuracion.Add(configuration);
        return configuration;
    }

    /* Crea administrador cuando faltan usuarios. */
    private static async Task LoadAdministratorAsync(AppDbContext context)
    {
        if (await context.Usuario.AnyAsync()) return;

        context.Usuario.Add(new Usuario
        {
            UsuarioCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                context.Usuario.Select(e => e.UsuarioCodigo), CodigoRegistro.Usuario, DateOnly.FromDateTime(DateTime.Today)),
            Nombre = "Administrador",
            NombreUsuario = "admin",
            ContrasenaHash = SeguridadContrasena.CrearHash("megmin2121"),
            Activo = true
        });
    }

    private static async Task LoadAccountsAsync(AppDbContext context)
    {
        var existing = await context.CuentaContable
            .Where(account => CatalogoContable.Codigos.Contains(account.ClavePlan!))
            .ToDictionaryAsync(account => account.ClavePlan!);
        foreach (var item in CatalogoContable.Cuentas)
        {
            if (!existing.TryGetValue(item.Codigo, out var account))
            {
                account = new CuentaContable
                {
                    ClavePlan = item.Codigo,
                    CuentaContableCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                        context.CuentaContable.Select(cuenta => cuenta.CuentaContableCodigo), CodigoRegistro.CuentaContable,
                        DateOnly.FromDateTime(DateTime.Today))
                };
                context.CuentaContable.Add(account);
            }

            account.Nombre = item.Nombre;
            account.TipoCuenta = item.Tipo;
            account.Naturaleza = item.Naturaleza;
            account.CuentaPadreID = null;
            account.EsCuentaSistema = true;
            account.Activa = true;
            if (context.Entry(account).State == EntityState.Added)
                await context.SaveChangesAsync();
        }
    }

    /* Crea período actual sin superposiciones. */
    private static async Task LoadCurrentPeriodAsync(AppDbContext context, Configuracion configuration)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (await context.PeriodoContable.AnyAsync(period => period.FechaInicio <= today && period.FechaFin >= today))
            return;

        var months = configuration.TipoPeriodoContable switch
        {
            TipoPeriodoContable.Mensual => 1,
            TipoPeriodoContable.Trimestral => 3,
            TipoPeriodoContable.Semestral => 6,
            TipoPeriodoContable.Anual => 12,
            _ => throw new InvalidOperationException("Configura un tipo de período contable válido.")
        };
        var firstMonth = (today.Month - 1) / months * months + 1;
        var start = new DateOnly(today.Year, firstMonth, 1);
        var end = start.AddMonths(months).AddDays(-1);
        if (await context.PeriodoContable.AnyAsync(period => period.FechaInicio <= end && period.FechaFin >= start))
            throw new InvalidOperationException("El período actual se superpone con otro. Revisa la configuración de períodos.");

        var code = await GeneradorCodigoRegistro.GenerarAsync(
            context.PeriodoContable.Select(period => period.PeriodoContableCodigo), CodigoRegistro.PeriodoContable, start);

        context.PeriodoContable.Add(new PeriodoContable
        {
            PeriodoContableCodigo = code,
            Anio = start.Year,
            Mes = start.Month,
            FechaInicio = start,
            FechaFin = end,
            Estado = EstadoPeriodoContable.Abierto
        });
    }
}
