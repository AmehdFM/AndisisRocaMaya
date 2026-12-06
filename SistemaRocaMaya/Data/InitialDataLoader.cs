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
- LoadAccountsAsync: Completa catálogo jerárquico de cuentas.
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
            UsuarioCodigo = "USR-ADMIN",
            Nombre = "Administrador",
            NombreUsuario = "admin",
            ContrasenaHash = SeguridadContrasena.CrearHash("megmin2121"),
            Activo = true
        });
    }

    /* Completa catálogo jerárquico de cuentas. */
    private static async Task LoadAccountsAsync(AppDbContext context)
    {
        var catalog = new (string Code, string Name, TipoCuenta Type, NaturalezaCuenta Nature, string? Parent)[]
        {
            ("1", "Activos", TipoCuenta.Activo, NaturalezaCuenta.Deudora, null),
            ("11", "Activos corrientes", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "1"),
            ("1101", "Caja", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "11"),
            ("1102", "Cuentas por cobrar a clientes", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "11"),
            ("1103", "Inventario de mercadería", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "11"),
            ("1104", "ISV de compras", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "11"),
            ("1105", "Pagos anticipados", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "11"),
            ("12", "Activos no corrientes", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "1"),
            ("1201", "Mobiliario y equipo", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "12"),
            ("1202", "Equipo de cómputo", TipoCuenta.Activo, NaturalezaCuenta.Deudora, "12"),
            ("1203", "Depreciación acumulada", TipoCuenta.Activo, NaturalezaCuenta.Acreedora, "12"),
            ("2", "Pasivos", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, null),
            ("21", "Pasivos corrientes", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "2"),
            ("2101", "Cuentas por pagar a proveedores", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "21"),
            ("2102", "ISV de ventas", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "21"),
            ("2103", "Otras cuentas por pagar", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "21"),
            ("22", "Pasivos no corrientes", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "2"),
            ("2201", "Préstamos a largo plazo", TipoCuenta.Pasivo, NaturalezaCuenta.Acreedora, "22"),
            ("3", "Patrimonio", TipoCuenta.Patrimonio, NaturalezaCuenta.Acreedora, null),
            ("31", "Patrimonio del propietario", TipoCuenta.Patrimonio, NaturalezaCuenta.Acreedora, "3"),
            ("3101", "Capital social", TipoCuenta.Patrimonio, NaturalezaCuenta.Acreedora, "31"),
            ("3102", "Aportaciones del propietario", TipoCuenta.Patrimonio, NaturalezaCuenta.Acreedora, "31"),
            ("3103", "Retiros del propietario", TipoCuenta.Patrimonio, NaturalezaCuenta.Deudora, "31"),
            ("3104", "Resultados acumulados", TipoCuenta.Patrimonio, NaturalezaCuenta.Acreedora, "31"),
            ("4", "Ingresos", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, null),
            ("41", "Ingresos del negocio", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, "4"),
            ("4101", "Ingresos por ventas", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, "41"),
            ("4102", "Ingresos por intereses cobrados", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, "41"),
            ("4103", "Ingresos por comisiones", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, "41"),
            ("4104", "Otros ingresos", TipoCuenta.Ingreso, NaturalezaCuenta.Acreedora, "41"),
            ("4105", "Devoluciones y descuentos sobre ventas", TipoCuenta.Ingreso, NaturalezaCuenta.Deudora, "41"),
            ("5", "Costos", TipoCuenta.Costo, NaturalezaCuenta.Deudora, null),
            ("51", "Costo de la mercadería", TipoCuenta.Costo, NaturalezaCuenta.Deudora, "5"),
            ("5101", "Costo de ventas", TipoCuenta.Costo, NaturalezaCuenta.Deudora, "51"),
            ("6", "Gastos", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, null),
            ("61", "Gastos operativos", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "6"),
            ("6101", "Alquiler", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6102", "Servicios públicos", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6103", "Sueldos y salarios", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6104", "Transporte y fletes", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6105", "Mantenimiento y reparaciones", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6106", "Papelería e insumos", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6107", "Depreciación", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6108", "Pérdidas y mermas de inventario", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("6109", "Otros gastos operativos", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "61"),
            ("62", "Gastos financieros", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "6"),
            ("6201", "Intereses pagados", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "62"),
            ("6202", "Comisiones financieras", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "62"),
            ("63", "Impuestos y tasas", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "6"),
            ("6301", "Gastos por impuestos y tasas", TipoCuenta.Gasto, NaturalezaCuenta.Deudora, "63")
        };

        await context.CuentaContable.Where(account => account.CuentaContableCodigo == "3101" && account.Nombre == "Capital inicial")
            .ExecuteUpdateAsync(accounts => accounts.SetProperty(account => account.Nombre, "Capital social"));

        var existing = await context.CuentaContable.AsNoTracking()
            .ToDictionaryAsync(account => account.CuentaContableCodigo!);
        foreach (var item in catalog)
        {
            if (existing.ContainsKey(item.Code)) continue;
            var account = new CuentaContable
            {
                CuentaContableCodigo = item.Code,
                Nombre = item.Name,
                TipoCuenta = item.Type,
                Naturaleza = item.Nature,
                CuentaPadreID = item.Parent is null ? null : existing[item.Parent].CuentaContableID,
                EsCuentaSistema = true,
                Activa = true
            };
            context.CuentaContable.Add(account);
            await context.SaveChangesAsync();
            existing.Add(item.Code, account);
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

        var code = $"PER-{start:yyyyMMdd}";
        if (await context.PeriodoContable.AnyAsync(period => period.PeriodoContableCodigo == code))
            throw new InvalidOperationException("El código del período actual ya existe con otras fechas.");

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
