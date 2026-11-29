using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Administra créditos comerciales, abonos, saldos pendientes y estados de vencimiento.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
- _cajaService: Servicio responsable del efectivo operativo.
- _contabilidadService: Servicio responsable del registro contable.
Métodos:
- CreditoService(AppDbContext context, ICajaService cajaService, IContabilidadService contabilidadService): Conecta créditos, caja y contabilidad.
- ObtenerPorIdAsync(int creditoId): Consulta créditos mediante identificador único.
- ObtenerPorClienteAsync(int clienteId): Lista créditos asociados al cliente.
- ObtenerPendientesAsync(): Lista créditos con saldos pendientes.
- ObtenerAbonosAsync(int creditoId): Lista abonos cronológicos del crédito.
- ObtenerSaldoClienteAsync(int clienteId): Suma capital e intereses pendientes.
- CrearAsync(Credito credito): Crea crédito asociado a venta.
- RegistrarAbonoAsync(int creditoId, decimal monto): Aplica abono priorizando intereses pendientes.
- ActualizarEstadosAsync(DateOnly fechaCorte): Actualiza estados crediticios según vencimiento.
*/
public class CreditoService : ICreditoService
{
    private readonly AppDbContext _context;
    private readonly ICajaService _cajaService;
    private readonly IContabilidadService _contabilidadService;

    /* Conecta créditos, caja y contabilidad. */
    public CreditoService(AppDbContext context, ICajaService cajaService, IContabilidadService contabilidadService)
    {
        _context = context;
        _cajaService = cajaService;
        _contabilidadService = contabilidadService;
    }

    /* Consulta créditos mediante identificador único. */
    public Task<Credito?> ObtenerPorIdAsync(int creditoId) =>
        _context.Credito.AsNoTracking().SingleOrDefaultAsync(c => c.CreditoID == creditoId);

    /* Lista créditos asociados al cliente. */
    public async Task<IReadOnlyList<Credito>> ObtenerPorClienteAsync(int clienteId) =>
        await _context.Credito.AsNoTracking().Where(c => c.ClienteID == clienteId)
            .OrderByDescending(c => c.FechaInicio).ToListAsync();

    /* Lista créditos con saldos pendientes. */
    public async Task<IReadOnlyList<Credito>> ObtenerPendientesAsync() =>
        await _context.Credito.AsNoTracking().Where(c => c.SaldoCapital > 0 || c.SaldoInteres > 0)
            .OrderBy(c => c.FechaVencimiento).ToListAsync();

    /* Lista abonos cronológicos del crédito. */
    public async Task<IReadOnlyList<AbonoCredito>> ObtenerAbonosAsync(int creditoId) =>
        await _context.AbonoCredito.AsNoTracking().Where(a => a.CreditoID == creditoId)
            .OrderBy(a => a.Fecha).ThenBy(a => a.AbonoCreditoID).ToListAsync();

    /* Suma capital e intereses pendientes. */
    public async Task<decimal> ObtenerSaldoClienteAsync(int clienteId)
    {
        var creditos = await ObtenerPorClienteAsync(clienteId);
        return creditos.Sum(c => (c.SaldoCapital ?? 0m) + (c.SaldoInteres ?? 0m));
    }

    /* Crea crédito asociado a venta. */
    public Task<Credito> CrearAsync(Credito credito) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (credito.CreditoID != 0) throw new ArgumentException("El crédito ya tiene un identificador.");
            var factura = await _context.FacturaVenta.AsNoTracking().SingleOrDefaultAsync(f => f.FacturaVentaID == credito.FacturaVentaID)
                ?? throw new InvalidOperationException("Primero registra la factura de venta.");
            if (factura.TipoPago != TipoPago.Credito || factura.ClienteID is null || factura.Total is null or <= 0 || factura.Fecha is null)
                throw new InvalidOperationException("La factura debe ser una venta a crédito válida con cliente.");
            if (credito.ClienteID.HasValue && credito.ClienteID != factura.ClienteID)
                throw new ArgumentException("El cliente no corresponde a la factura.");
            if (await _context.Credito.AnyAsync(c => c.FacturaVentaID == factura.FacturaVentaID))
                throw new InvalidOperationException("La factura ya tiene un crédito.");
            credito.ClienteID = factura.ClienteID;
            var inicio = DateOnly.FromDateTime(factura.Fecha.Value);
            if (credito.FechaInicio.HasValue && credito.FechaInicio != inicio)
                throw new ArgumentException("La fecha inicial debe coincidir con la fecha de la venta.");
            if (credito.FechaVencimiento is null || credito.FechaVencimiento < inicio)
                throw new ArgumentException("Indica un vencimiento igual o posterior al inicio.");
            credito.FechaInicio = inicio;
            credito.TasaInteres ??= 0m;
            if (credito.TasaInteres < 0) throw new ArgumentException("La tasa de interés no puede ser negativa.");
            if (credito.SaldoInteres.GetValueOrDefault() != 0m)
                throw new ArgumentException("Los créditos nuevos comienzan sin intereses devengados.");
            credito.MontoCapital = factura.Total;
            credito.SaldoCapital = factura.Total;
            credito.SaldoInteres = 0m;
            credito.Estado = credito.FechaVencimiento < DateOnly.FromDateTime(DateTime.Today)
                ? EstadoCredito.Vencido : EstadoCredito.Vigente;
            credito.CreditoCodigo = string.IsNullOrWhiteSpace(credito.CreditoCodigo)
                ? $"CRE-{Guid.NewGuid():N}" : credito.CreditoCodigo.Trim();
            if (await _context.Credito.AnyAsync(c => c.CreditoCodigo == credito.CreditoCodigo))
                throw new InvalidOperationException("El código del crédito ya existe.");
            _context.Credito.Add(credito);
            await _context.SaveChangesAsync();
            return credito;
        });

    /* Aplica abono priorizando intereses pendientes. */
    public Task<AbonoCredito> RegistrarAbonoAsync(int creditoId, decimal monto) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (monto <= 0 || decimal.Round(monto, 2) != monto)
                throw new ArgumentException("El abono debe ser positivo y tener hasta dos decimales.");
            var credito = await _context.Credito.FindAsync(creditoId)
                ?? throw new InvalidOperationException("Crédito no encontrado.");
            if (credito.FechaInicio is null || credito.FechaVencimiento is null
                || credito.SaldoCapital is null or < 0 || credito.SaldoInteres is null or < 0)
                throw new InvalidOperationException("El crédito no tiene fechas y saldos válidos.");
            if (monto > credito.SaldoCapital + credito.SaldoInteres)
                throw new ArgumentException("El abono no puede superar el saldo pendiente.");
            var interes = Math.Min(monto, credito.SaldoInteres.Value);
            var capital = monto - interes;
            var abono = new AbonoCredito
            {
                CreditoID = creditoId,
                Fecha = DateTime.Now,
                MontoTotal = monto,
                AbonoInteres = interes,
                AbonoCapital = capital
            };
            credito.SaldoInteres -= interes;
            credito.SaldoCapital -= capital;
            credito.Estado = credito.SaldoCapital + credito.SaldoInteres == 0m ? EstadoCredito.Liquidado
                : credito.FechaVencimiento < DateOnly.FromDateTime(DateTime.Today) ? EstadoCredito.Vencido : EstadoCredito.Vigente;
            _context.AbonoCredito.Add(abono);
            await _context.SaveChangesAsync();
            await _cajaService.RegistrarMovimientoAsync(new MovimientoCaja
            {
                AbonoCreditoID = abono.AbonoCreditoID,
                TipoMovimiento = TipoMovimientoCaja.Ingreso,
                Concepto = $"Abono a crédito {credito.CreditoCodigo}",
                Monto = monto
            });
            await _contabilidadService.RegistrarAbonoAsync(abono.AbonoCreditoID);
            return abono;
        });

    /* Actualiza estados crediticios según vencimiento. */
    public async Task ActualizarEstadosAsync(DateOnly fechaCorte)
    {
        if (fechaCorte != DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Actualiza los estados a la fecha actual; usa reportes para consultas históricas.");
        var creditos = await _context.Credito.ToListAsync();
        foreach (var credito in creditos)
        {
            if (credito.SaldoCapital is null or < 0 || credito.SaldoInteres is null or < 0 || credito.FechaVencimiento is null)
                throw new InvalidOperationException("Un crédito no tiene saldo o vencimiento válido.");
            credito.Estado = credito.SaldoCapital + credito.SaldoInteres == 0m ? EstadoCredito.Liquidado
                : credito.FechaVencimiento < fechaCorte ? EstadoCredito.Vencido : EstadoCredito.Vigente;
        }
        await _context.SaveChangesAsync();
    }
}
