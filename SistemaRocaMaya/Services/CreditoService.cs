using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;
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
- RegistrarAbonoAsync: Aplica abonos y permite a gerencia registrarlos sin caja abierta.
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

    public async Task<IReadOnlyList<FacturaCreditoCliente>> ObtenerFacturasClienteAsync(int clienteId)
    {
        var creditos = await ObtenerPorClienteAsync(clienteId);
        if (creditos.Count == 0) return [];
        var facturaIds = creditos.Select(credito => credito.FacturaVentaID).OfType<int>().ToArray();
        var creditoIds = creditos.Select(credito => (int?)credito.CreditoID).ToArray();

        var facturas = await _context.FacturaVenta.AsNoTracking()
            .Where(factura => facturaIds.Contains(factura.FacturaVentaID))
            .ToDictionaryAsync(factura => factura.FacturaVentaID);

        var lineas = await (from detalle in _context.FacturaVentaDetalle.AsNoTracking()
                            join producto in _context.Producto.AsNoTracking()
                                on detalle.ProductoID equals (int?)producto.ProductoID into productos
                            from producto in productos.DefaultIfEmpty()
                            where detalle.FacturaVentaID.HasValue && facturaIds.Contains(detalle.FacturaVentaID.Value)
                            orderby detalle.FacturaVentaDetalleID
                            select new { detalle.FacturaVentaID, detalle.ProductoID, detalle.Cantidad, detalle.PrecioUnitario,
                                detalle.Subtotal, detalle.Impuesto, producto.Nombre }).ToListAsync();

        var abonos = await _context.AbonoCredito.AsNoTracking().Where(abono => creditoIds.Contains(abono.CreditoID))
            .OrderBy(abono => abono.Fecha).ThenBy(abono => abono.AbonoCreditoID).ToListAsync();

        var productosPorFactura = lineas.GroupBy(linea => new
            { linea.FacturaVentaID, linea.ProductoID, linea.Nombre, linea.PrecioUnitario })
            .ToLookup(grupo => grupo.Key.FacturaVentaID, grupo => new ProductoCreditoCliente(
                grupo.Key.Nombre ?? "Producto", grupo.Sum(linea => linea.Cantidad ?? 0), grupo.Key.PrecioUnitario,
                grupo.Sum(linea => (linea.Subtotal ?? 0m) + (linea.Impuesto ?? 0m))));
        var abonosPorCredito = abonos.ToLookup(abono => abono.CreditoID);

        return creditos.Select(credito => new FacturaCreditoCliente(credito,
            credito.FacturaVentaID is { } facturaId ? facturas.GetValueOrDefault(facturaId) : null,
            productosPorFactura[credito.FacturaVentaID].ToArray(), abonosPorCredito[credito.CreditoID].ToArray())).ToArray();
    }

    public async Task<IReadOnlyList<int>> ObtenerIdsClientesConCreditoAsync() =>
        await _context.Credito.AsNoTracking().Where(credito => credito.ClienteID.HasValue)
            .Select(credito => credito.ClienteID!.Value).Distinct().ToListAsync();

    /* Lista créditos con saldos pendientes. */
    public async Task<IReadOnlyList<Credito>> ObtenerPendientesAsync() =>
        await _context.Credito.AsNoTracking().Where(c => c.SaldoCapital > 0 || c.SaldoInteres > 0)
            .OrderBy(c => c.FechaVencimiento).ToListAsync();

    public async Task<IReadOnlyList<VentaCreditoSesion>> ObtenerVentasSesionActualAsync()
    {
        if (await ObtenerAperturaActualAsync() is not DateTime apertura) return [];
        var ahora = DateTime.Now;
        var ventas = await (from credito in _context.Credito.AsNoTracking()
                            join factura in _context.FacturaVenta.AsNoTracking()
                                on credito.FacturaVentaID equals (int?)factura.FacturaVentaID
                            where factura.TipoPago == TipoPago.Credito && factura.Fecha >= apertura && factura.Fecha <= ahora
                            orderby factura.Fecha, factura.FacturaVentaID
                            select new { Credito = credito, Fecha = factura.Fecha!.Value, factura.FacturaVentaID }).ToListAsync();
        var ids = ventas.Select(venta => (int?)venta.FacturaVentaID).ToArray();
        if (ids.Length == 0) return [];

        var detalles = await (from linea in _context.FacturaVentaDetalle.AsNoTracking()
                              join producto in _context.Producto.AsNoTracking()
                                  on linea.ProductoID equals (int?)producto.ProductoID
                              where ids.Contains(linea.FacturaVentaID)
                              orderby linea.FacturaVentaDetalleID
                              select new { linea.FacturaVentaID, linea.ProductoID, producto.Nombre, linea.Cantidad }).ToListAsync();
        var productos = detalles.ToLookup(linea => linea.FacturaVentaID);
        return ventas.Select(venta => new VentaCreditoSesion(venta.Credito, venta.Fecha,
            string.Join(", ", productos[venta.FacturaVentaID].GroupBy(linea => new { linea.ProductoID, linea.Nombre })
                .Select(grupo => $"{grupo.Key.Nombre} × {grupo.Sum(linea => linea.Cantidad ?? 0)}")))).ToArray();
    }

    private async Task<DateTime?> ObtenerAperturaActualAsync()
    {
        var sesion = await _cajaService.ObtenerSesionAbiertaAsync();
        return sesion?.Fecha is DateOnly fecha && sesion.HoraApertura is TimeOnly hora
            ? fecha.ToDateTime(hora) : null;
    }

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
            if (credito.FechaVencimiento.HasValue && credito.FechaVencimiento < inicio)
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
            credito.CreditoCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                _context.Credito.Select(e => e.CreditoCodigo), CodigoRegistro.Credito, inicio);
            _context.Credito.Add(credito);
            await _context.SaveChangesAsync();
            return credito;
        });

    /* Aplica abono priorizando intereses pendientes. */
    public Task<AbonoCredito> RegistrarAbonoAsync(int creditoId, decimal monto, bool requiereCajaAbierta = true, bool soloSesionActual = false) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (monto <= 0 || decimal.Round(monto, 2) != monto)
                throw new ArgumentException("El abono debe ser positivo y tener hasta dos decimales.");
            var credito = await _context.Credito.FindAsync(creditoId)
                ?? throw new InvalidOperationException("Crédito no encontrado.");
            if (soloSesionActual)
            {
                var apertura = await ObtenerAperturaActualAsync();
                var fechaVenta = await _context.FacturaVenta.AsNoTracking()
                    .Where(factura => factura.FacturaVentaID == credito.FacturaVentaID && factura.TipoPago == TipoPago.Credito)
                    .Select(factura => factura.Fecha).SingleOrDefaultAsync();
                if (apertura is null || fechaVenta is null || fechaVenta < apertura || fechaVenta > DateTime.Now)
                    throw new InvalidOperationException("Solo puedes cobrar ventas a crédito de la sesión de caja actual.");
            }
            if (credito.FechaInicio is null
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
            }, requiereCajaAbierta);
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
            if (credito.SaldoCapital is null or < 0 || credito.SaldoInteres is null or < 0)
                throw new InvalidOperationException("Un crédito no tiene saldo o vencimiento válido.");
            credito.Estado = credito.SaldoCapital + credito.SaldoInteres == 0m ? EstadoCredito.Liquidado
                : credito.FechaVencimiento < fechaCorte ? EstadoCredito.Vencido : EstadoCredito.Vigente;
        }
        await _context.SaveChangesAsync();
    }
}
