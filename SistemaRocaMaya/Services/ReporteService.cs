using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services;

/*
Construye reportes contables, financieros, crediticios y comerciales consultando operaciones registradas.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- ReporteService(AppDbContext context): Inicializa contexto para consultar reportes.
- ObtenerLibroDiarioAsync(DateOnly desde, DateOnly hasta): Construye diario contable del período.
- ObtenerLibroMayorAsync(int cuentaId, DateOnly desde, DateOnly hasta): Construye mayor con saldos acumulados.
- ObtenerVentasSesionAsync(int sesionCajaId): Lista facturas y productos de una sesión.
- ObtenerKardexAsync(int productoId, DateOnly desde, DateOnly hasta): Construye movimientos valorizados del producto.
- ObtenerEstadoResultadosAsync(DateOnly desde, DateOnly hasta): Calcula ingresos, costos y utilidad.
- ObtenerSituacionFinancieraAsync(DateOnly fechaCorte): Calcula equilibrio patrimonial al corte.
- ObtenerAntiguedadSaldosAsync(DateOnly fechaCorte): Clasifica saldos históricos según mora.
- ObtenerIndicadoresAsync(DateOnly desde, DateOnly hasta): Calcula razones financieras del período.
- ObtenerHistorialComprasProveedorAsync(int? proveedorId, DateOnly desde, DateOnly hasta): Compara costos históricos del proveedor.
- ObtenerDiarioHastaAsync(DateOnly fechaCorte): Consulta movimientos contables hasta corte.
- AgruparSaldos(IEnumerable<FilaDiario> diario): Agrupa importes calculando saldos naturales.
- ValidarPeriodo(DateOnly desde, DateOnly hasta): Valida orden cronológico del período.
- Dividir(decimal numerador, decimal denominador, decimal factor = 1m): Divide redondeando con base positiva.
- Movimiento(FilaDiario fila): Calcula importe según naturaleza contable.
- Inventario(SituacionFinancieraReporte? estado): Obtiene saldo contable del inventario.
*/
public class ReporteService : IReporteService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para consultar reportes. */
    public ReporteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DateOnly?> ObtenerPrimeraFechaContableAsync()
    {
        var fecha = await _context.AsientoContable.AsNoTracking()
            .Where(asiento => asiento.Fecha.HasValue)
            .OrderBy(asiento => asiento.Fecha).Select(asiento => asiento.Fecha).FirstOrDefaultAsync();
        return fecha.HasValue ? DateOnly.FromDateTime(fecha.Value) : null;
    }

    public async Task<IReadOnlyList<IndicadorFinanciero>> ObtenerIndicadoresMesAsync(DateOnly mes)
    {
        var inicio = new DateOnly(mes.Year, mes.Month, 1);
        var fin = new DateOnly(mes.Year, mes.Month, DateTime.DaysInMonth(mes.Year, mes.Month));
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        if (inicio > hoy) return [];
        if (fin >= hoy) return await ObtenerIndicadoresAsync(inicio, hoy);

        var guardado = await _context.IndicadoresMes.AsNoTracking().SingleOrDefaultAsync(item => item.Mes == inicio);
        if (guardado is not null) return JsonSerializer.Deserialize<IndicadorFinanciero[]>(guardado.Valores)!;
        var valores = await ObtenerIndicadoresAsync(inicio, fin);
        if (!valores.Any(item => item.Valor.HasValue)) return valores;

        await _context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "IndicadoresMes" ("Mes", "Valores")
            VALUES ({inicio}, {JsonSerializer.Serialize(valores)})
            ON CONFLICT ("Mes") DO NOTHING
            """);
        var persistido = await _context.IndicadoresMes.AsNoTracking().SingleAsync(item => item.Mes == inicio);
        return JsonSerializer.Deserialize<IndicadorFinanciero[]>(persistido.Valores)!;
    }

    /* Construye diario contable del período. */
    public async Task<IReadOnlyList<FilaDiario>> ObtenerLibroDiarioAsync(DateOnly desde, DateOnly hasta)
    {
        ValidarPeriodo(desde, hasta);
        var diario = await ObtenerDiarioHastaAsync(hasta);
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        return diario.Where(f => f.Fecha >= inicio)
            .OrderBy(f => f.Fecha).ThenBy(f => f.AsientoContableID)
            .ThenBy(OrdenLineaDiario).ToArray();
    }

    /* Construye mayor con saldos acumulados. */
    public async Task<IReadOnlyList<FilaMayor>> ObtenerLibroMayorAsync(int cuentaId, DateOnly desde, DateOnly hasta)
    {
        ValidarPeriodo(desde, hasta);
        var cuenta = await _context.CuentaContable.AsNoTracking().SingleOrDefaultAsync(c => c.CuentaContableID == cuentaId)
            ?? throw new InvalidOperationException("Cuenta contable no encontrada.");
        var gastosOperativos = cuenta.ClavePlan == CatalogoContable.GastosOperativos;
        var diario = (await ObtenerDiarioHastaAsync(hasta)).Where(f => f.CuentaContableID == cuentaId
            || (gastosOperativos && CatalogoContable.GastosOperativosHistoricos.Contains(f.ClavePlan))).ToArray();
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        /* Calcula importe según naturaleza contable. */
        decimal Movimiento(FilaDiario fila) => cuenta.Naturaleza == NaturalezaCuenta.Deudora
            ? fila.Debe - fila.Haber : fila.Haber - fila.Debe;
        var saldo = diario.Where(f => f.Fecha < inicio).Sum(Movimiento);
        var filas = new List<FilaMayor> { new(null, "", "Saldo inicial", 0m, 0m, saldo) };
        foreach (var fila in diario.Where(f => f.Fecha >= inicio))
        {
            saldo += Movimiento(fila);
            filas.Add(new(fila.Fecha, fila.Codigo, fila.Descripcion, fila.Debe, fila.Haber, saldo, fila.AsientoContableID));
        }
        return filas;
    }

    /* Consulta contado por sus movimientos y crédito por el horario de la sesión. */
    public async Task<IReadOnlyList<VentaSesion>> ObtenerVentasSesionAsync(int sesionCajaId)
    {
        var sesion = await _context.SesionCaja.AsNoTracking().SingleOrDefaultAsync(s => s.SesionCajaID == sesionCajaId)
            ?? throw new InvalidOperationException("Sesión de caja no encontrada.");
        if (sesion.Fecha is not DateOnly fecha || sesion.HoraApertura is not TimeOnly hora)
            throw new InvalidOperationException("La sesión no tiene fecha y hora de apertura.");
        var inicio = fecha.ToDateTime(hora);
        var siguiente = await _context.SesionCaja.AsNoTracking()
            .Where(s => s.Fecha > fecha || s.Fecha == fecha && s.HoraApertura > hora)
            .OrderBy(s => s.Fecha).ThenBy(s => s.HoraApertura).FirstOrDefaultAsync();
        var siguienteApertura = siguiente?.Fecha?.ToDateTime(siguiente.HoraApertura ?? TimeOnly.MinValue);
        /* Toda venta exige caja abierta. La siguiente apertura también delimita sesiones de varios días. */
        var facturas = await _context.FacturaVenta.AsNoTracking()
            .Where(f => f.TipoPago == TipoPago.Contado && _context.MovimientoCaja.Any(m =>
                m.SesionCajaID == sesionCajaId && m.FacturaVentaID == f.FacturaVentaID && m.TipoMovimiento == TipoMovimientoCaja.Ingreso)
                || f.TipoPago == TipoPago.Credito && f.Fecha >= inicio
                    && (!siguienteApertura.HasValue || f.Fecha < siguienteApertura.Value))
            .OrderBy(f => f.Fecha).ThenBy(f => f.FacturaVentaID).ToListAsync();
        var ids = facturas.Select(f => f.FacturaVentaID).ToArray();
        var detalles = await (from d in _context.FacturaVentaDetalle.AsNoTracking()
                              join p in _context.Producto on d.ProductoID equals p.ProductoID
                              where ids.Contains(d.FacturaVentaID ?? 0)
                              orderby d.FacturaVentaDetalleID
                              select new { d.FacturaVentaID, d.ProductoID, p.Nombre, d.Cantidad,
                                  d.PrecioUnitario, d.Subtotal, d.Impuesto }).ToListAsync();
        var abonos = await (from movimiento in _context.MovimientoCaja.AsNoTracking()
                            join abono in _context.AbonoCredito on movimiento.AbonoCreditoID equals (int?)abono.AbonoCreditoID
                            join credito in _context.Credito on abono.CreditoID equals (int?)credito.CreditoID
                            join factura in _context.FacturaVenta on credito.FacturaVentaID equals (int?)factura.FacturaVentaID
                            where movimiento.SesionCajaID == sesionCajaId && movimiento.TipoMovimiento == TipoMovimientoCaja.Ingreso
                            orderby movimiento.MovimientoCajaID
                            select new { factura.FacturaVentaID, factura.FacturaVentaCodigo, factura.FolioExterno, abono.Fecha, credito.ClienteID, abono.MontoTotal })
            .ToListAsync();
        var clientesIds = facturas.Where(f => f.TipoPago == TipoPago.Credito).Select(f => f.ClienteID)
            .Concat(abonos.Select(a => a.ClienteID)).OfType<int>().Distinct().ToArray();
        var clientes = await _context.Cliente.AsNoTracking().Where(c => clientesIds.Contains(c.ClienteID))
            .ToDictionaryAsync(c => c.ClienteID, c => c.Nombre);
        string NombreCliente(int? id) => id is int clienteId ? clientes.GetValueOrDefault(clienteId) ?? "—" : "—";

        var porFactura = detalles.ToLookup(d => d.FacturaVentaID);
        var filasVentas = facturas.SelectMany(factura =>
        {
            var esCredito = factura.TipoPago == TipoPago.Credito;
            return porFactura[factura.FacturaVentaID]
                .GroupBy(linea => new { linea.ProductoID, linea.Nombre, linea.PrecioUnitario })
                .Select(grupo => new VentaSesion(factura.FacturaVentaID, factura.FacturaVentaCodigo ?? "", factura.Fecha,
                    esCredito ? NombreCliente(factura.ClienteID) : "Consumidor final", grupo.Key.Nombre ?? "",
                    grupo.Sum(linea => linea.Cantidad ?? 0), grupo.Key.PrecioUnitario,
                    grupo.Sum(linea => (linea.Subtotal ?? 0m) + (linea.Impuesto ?? 0m)),
                    esCredito ? "Crédito" : "Contado", factura.Total, factura.FolioExterno));
        });
        var filasAbonos = abonos.Select(abono => new VentaSesion(abono.FacturaVentaID, abono.FacturaVentaCodigo ?? "", abono.Fecha,
            NombreCliente(abono.ClienteID), "—", null, null, abono.MontoTotal ?? 0m, "Abono", FolioExterno: abono.FolioExterno));
        return filasVentas.Concat(filasAbonos).OrderBy(fila => fila.Fecha).ToArray();
    }

    /* Construye movimientos valorizados del producto. */
    public async Task<IReadOnlyList<FilaKardex>> ObtenerKardexAsync(int productoId, DateOnly desde, DateOnly hasta)
    {
        ValidarPeriodo(desde, hasta);
        var producto = await _context.Producto.AsNoTracking().Where(p => p.ProductoID == productoId)
            .Select(p => new { p.Nombre }).SingleOrDefaultAsync()
            ?? throw new InvalidOperationException("Producto no encontrado.");
        var nombre = string.IsNullOrWhiteSpace(producto.Nombre) ? $"producto {productoId}" : producto.Nombre;
        string Concepto(string operacion, string? codigo) => string.IsNullOrWhiteSpace(codigo)
            ? $"{operacion} de {nombre}" : $"{operacion} de {nombre} · {codigo}";
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.ToDateTime(TimeOnly.MaxValue);
        var compras = await (from d in _context.FacturaCompraDetalle.AsNoTracking()
                             join f in _context.FacturaCompra on d.FacturaCompraID equals f.FacturaCompraID
                             where d.ProductoID == productoId && f.Fecha <= fin
                             select new { f.Fecha, f.FacturaCompraID, Codigo = f.FacturaCompraCodigo, f.FolioExterno, Id = d.FacturaCompraDetalleID, d.Cantidad, Costo = d.CostoUnitario }).ToListAsync();
        var ventas = await (from d in _context.FacturaVentaDetalle.AsNoTracking()
                            join f in _context.FacturaVenta on d.FacturaVentaID equals f.FacturaVentaID
                            where d.ProductoID == productoId && f.Fecha <= fin
                            select new { f.Fecha, f.FacturaVentaID, Codigo = f.FacturaVentaCodigo, f.FolioExterno, Id = d.FacturaVentaDetalleID, d.Cantidad, Costo = d.CostoUnitario }).ToListAsync();
        var movimientos = compras.Select(c => new MovimientoInventario(c.Fecha!.Value,
                ReferenciaDocumento.Crear("Compra", c.FacturaCompraID, c.Codigo, "COM-", c.FolioExterno) with { Texto = Concepto("Compra", c.Codigo) },
                c.Id, c.Cantidad ?? 0, 0, c.Costo ?? 0m))
            .Concat(ventas.Select(v => new MovimientoInventario(v.Fecha!.Value,
                ReferenciaDocumento.CrearVenta(v.FacturaVentaID, v.Codigo, v.FolioExterno) with { Texto = Concepto("Venta", v.Codigo) },
                v.Id, 0, v.Cantidad ?? 0, v.Costo ?? 0m)))
            .OrderBy(m => m.Fecha).ThenBy(m => m.Entrada > 0 ? 0 : 1).ThenBy(m => m.Id);
        var filas = new List<FilaKardex>();
        var existencia = 0;
        var valor = 0m;
        foreach (var movimiento in movimientos)
        {
            existencia += movimiento.Entrada - movimiento.Salida;
            valor += (movimiento.Entrada - movimiento.Salida) * movimiento.Costo;
            if (movimiento.Fecha >= inicio)
                filas.Add(new(movimiento.Fecha, movimiento.Referencia, movimiento.Entrada, movimiento.Salida,
                    movimiento.Costo, existencia, valor));
        }
        return filas;
    }

    /* Calcula ingresos, costos y utilidad. */
    public async Task<EstadoResultadosReporte> ObtenerEstadoResultadosAsync(DateOnly desde, DateOnly hasta)
    {
        var diario = await ObtenerLibroDiarioAsync(desde, hasta);
        var cuentas = AgruparSaldos(diario).Where(c => c.TipoCuenta is TipoCuenta.Ingreso or TipoCuenta.Costo or TipoCuenta.Gasto).ToArray();
        var ingresos = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Ingreso).Sum(c => c.Haber - c.Debe);
        var costos = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Costo).Sum(c => c.Debe - c.Haber);
        var gastos = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Gasto).Sum(c => c.Debe - c.Haber);
        return new(cuentas, ingresos, costos, gastos, ingresos - costos - gastos);
    }

    /* Calcula equilibrio patrimonial al corte. */
    public async Task<SituacionFinancieraReporte> ObtenerSituacionFinancieraAsync(DateOnly fechaCorte)
    {
        var cuentas = AgruparSaldos(await ObtenerDiarioHastaAsync(fechaCorte));
        var activos = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Activo).Sum(c => c.Debe - c.Haber);
        var pasivos = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Pasivo).Sum(c => c.Haber - c.Debe);
        var capital = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Patrimonio).Sum(c => c.Haber - c.Debe);
        var resultado = cuentas.Where(c => c.TipoCuenta == TipoCuenta.Ingreso).Sum(c => c.Haber - c.Debe)
            - cuentas.Where(c => c.TipoCuenta is TipoCuenta.Costo or TipoCuenta.Gasto).Sum(c => c.Debe - c.Haber);
        var patrimonio = capital + resultado;
        return new(cuentas, activos, pasivos, patrimonio, resultado, activos - pasivos - patrimonio);
    }

    /* Clasifica saldos históricos según mora. */
    public async Task<IReadOnlyList<AntiguedadSaldo>> ObtenerAntiguedadSaldosAsync(DateOnly fechaCorte)
    {
        var creditos = await _context.Credito.AsNoTracking().Where(c => c.FechaInicio <= fechaCorte).ToListAsync();
        var clientes = await _context.Cliente.AsNoTracking().ToDictionaryAsync(c => c.ClienteID);
        var abonos = await _context.AbonoCredito.AsNoTracking().ToListAsync();
        var fin = fechaCorte.ToDateTime(TimeOnly.MaxValue);
        var filas = new List<AntiguedadSaldo>();
        foreach (var credito in creditos)
        {
            if (credito.ClienteID is not int clienteId || !clientes.TryGetValue(clienteId, out var cliente)
                || credito.MontoCapital is null)
                throw new InvalidOperationException("Un crédito no tiene cliente o capital válido.");
            var pagos = abonos.Where(a => a.CreditoID == credito.CreditoID).ToArray();
            var pagosAlCorte = pagos.Where(a => a.Fecha <= fin).ToArray();
            var capital = credito.MontoCapital.Value - pagosAlCorte.Sum(a => a.AbonoCapital ?? 0m);
            var interes = (credito.SaldoInteres ?? 0m) + pagos.Sum(a => a.AbonoInteres ?? 0m)
                - pagosAlCorte.Sum(a => a.AbonoInteres ?? 0m);
            var saldo = capital + interes;
            if (saldo <= 0) continue;
            var dias = credito.FechaVencimiento is DateOnly vencimiento ? Math.Max(0, fechaCorte.DayNumber - vencimiento.DayNumber) : 0;
            filas.Add(new(clienteId, cliente.Nombre ?? "", credito.CreditoID, credito.FechaVencimiento, saldo, dias,
                dias == 0 ? saldo : 0m, dias is >= 1 and <= 30 ? saldo : 0m,
                dias is >= 31 and <= 60 ? saldo : 0m, dias is >= 61 and <= 90 ? saldo : 0m, dias > 90 ? saldo : 0m));
        }
        return filas.OrderByDescending(f => f.DiasMora).ThenBy(f => f.ClienteNombre).ToArray();
    }

    /* Calcula razones financieras del período. */
    public async Task<IReadOnlyList<IndicadorFinanciero>> ObtenerIndicadoresAsync(DateOnly desde, DateOnly hasta)
    {
        ValidarPeriodo(desde, hasta);
        var resultados = await ObtenerEstadoResultadosAsync(desde, hasta);
        var cierre = await ObtenerSituacionFinancieraAsync(hasta);
        var activoCorriente = cierre.Cuentas.Where(c => c.TipoCuenta == TipoCuenta.Activo && c.ClavePlan.StartsWith("11"))
            .Sum(c => c.Debe - c.Haber);
        var pasivoCorriente = cierre.Cuentas.Where(c => c.TipoCuenta == TipoCuenta.Pasivo && c.ClavePlan.StartsWith("21"))
            .Sum(c => c.Haber - c.Debe);
        var inventario = cierre.Cuentas.Where(c => c.ClavePlan == CatalogoContable.Inventario)
            .Sum(c => c.Debe - c.Haber);
        var ventasNetas = resultados.Cuentas.Where(c => c.TipoCuenta == TipoCuenta.Ingreso && !CatalogoContable.EsOtroIngreso(c.ClavePlan))
            .Sum(c => c.Haber - c.Debe);
        return new IndicadorFinanciero[]
        {
            new("Margen bruto", Dividir(ventasNetas - resultados.Costos, ventasNetas, 100m), "%"),
            new("Margen neto", Dividir(resultados.UtilidadNeta, resultados.Ingresos, 100m), "%"),
            new("Liquidez corriente", Dividir(activoCorriente, pasivoCorriente), "veces"),
            new("Prueba ácida", Dividir(activoCorriente - inventario, pasivoCorriente), "veces"),
            new("Endeudamiento total", Dividir(cierre.Pasivos, cierre.Activos, 100m), "%"),
            new("Rentabilidad del patrimonio", Dividir(resultados.UtilidadNeta, cierre.Patrimonio, 100m), "%")
        };
    }

    /* Compara costos históricos del proveedor. */
    public async Task<IReadOnlyList<HistorialCompraProveedor>> ObtenerHistorialComprasProveedorAsync(int? proveedorId, DateOnly desde, DateOnly hasta)
    {
        ValidarPeriodo(desde, hasta);
        if (proveedorId.HasValue && !await _context.Proveedor.AnyAsync(p => p.ProveedorID == proveedorId))
            throw new InvalidOperationException("Proveedor no encontrado.");
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.ToDateTime(TimeOnly.MaxValue);
        var compras = await (from d in _context.FacturaCompraDetalle.AsNoTracking()
                             join f in _context.FacturaCompra on d.FacturaCompraID equals f.FacturaCompraID
                             join p in _context.Producto on d.ProductoID equals p.ProductoID
                             join proveedor in _context.Proveedor on f.ProveedorID equals proveedor.ProveedorID into proveedores
                             from proveedor in proveedores.DefaultIfEmpty()
                             where (!proveedorId.HasValue || f.ProveedorID == proveedorId) && f.Fecha <= fin
                             orderby f.Fecha, f.FacturaCompraID, d.FacturaCompraDetalleID
                             select new { Factura = f, Detalle = d, ProductoNombre = p.Nombre, ProveedorNombre = proveedor.Nombre })
            .ToListAsync();
        var anteriores = new Dictionary<(int? Proveedor, int Producto), decimal>();
        var filas = new List<HistorialCompraProveedor>();
        foreach (var compra in compras)
        {
            var productoId = compra.Detalle.ProductoID!.Value;
            var clave = (compra.Factura.ProveedorID, productoId);
            var costo = compra.Detalle.CostoUnitario ?? 0m;
            var tieneAnterior = anteriores.TryGetValue(clave, out var anterior);
            if (compra.Factura.Fecha >= inicio)
                filas.Add(new(compra.Factura.FacturaCompraID, compra.Factura.FacturaCompraCodigo ?? "",
                    compra.Factura.Fecha!.Value, productoId, compra.ProductoNombre ?? "", compra.Detalle.Cantidad ?? 0,
                    costo, tieneAnterior ? anterior : null, tieneAnterior ? Dividir(costo - anterior, anterior, 100m) : null,
                    (compra.Detalle.Subtotal ?? 0m) + (compra.Detalle.Impuesto ?? 0m))
                {
                    ProveedorID = compra.Factura.ProveedorID,
                    ProveedorNombre = compra.ProveedorNombre ?? "Sin proveedor",
                    TipoPago = compra.Factura.TipoPago,
                    FolioExterno = compra.Factura.FolioExterno
                });
            anteriores[clave] = costo;
        }
        return filas;
    }

    /* Consulta movimientos contables hasta corte. */
    private async Task<IReadOnlyList<FilaDiario>> ObtenerDiarioHastaAsync(DateOnly fechaCorte)
    {
        var fin = fechaCorte.ToDateTime(TimeOnly.MaxValue);
        var registros = await (from d in _context.AsientoContableDetalle.AsNoTracking()
                               join a in _context.AsientoContable on d.AsientoContableID equals a.AsientoContableID
                               join c in _context.CuentaContable on d.CuentaContableID equals c.CuentaContableID
                               join v in _context.FacturaVenta on a.FacturaVentaID equals (int?)v.FacturaVentaID into ventas
                               from venta in ventas.DefaultIfEmpty()
                               join f in _context.FacturaCompra on a.FacturaCompraID equals (int?)f.FacturaCompraID into compras
                               from compra in compras.DefaultIfEmpty()
                               where a.Fecha <= fin
                               orderby a.Fecha, a.AsientoContableID, d.AsientoContableDetalleID
                               select new
                               {
                                   Asiento = a, Detalle = d, Cuenta = c,
                                   Folio = venta.FolioExterno ?? compra.FolioExterno,
                                   Pago = venta.TipoPago ?? compra.TipoPago
                               }).ToListAsync();
        var conceptos = registros.GroupBy(r => r.Asiento.AsientoContableID).ToDictionary(grupo => grupo.Key, grupo =>
        {
            var primero = grupo.First();
            var cuentaCompra = grupo.FirstOrDefault(r => r.Detalle.Debe > 0m &&
                r.Cuenta.ClavePlan?.StartsWith("12", StringComparison.Ordinal) == true)?.Cuenta;
            return ConceptoDiario(primero.Asiento, primero.Pago, cuentaCompra?.Nombre);
        });
        return registros.Select(r => new FilaDiario(r.Asiento.AsientoContableID, r.Asiento.Fecha!.Value,
            r.Asiento.AsientoContableCodigo ?? "", conceptos[r.Asiento.AsientoContableID], r.Cuenta.CuentaContableID,
            r.Cuenta.CuentaContableCodigo ?? "", r.Cuenta.Nombre ?? "",
            r.Cuenta.TipoCuenta ?? throw new InvalidOperationException("Una cuenta no tiene clasificación."),
            r.Cuenta.Naturaleza ?? throw new InvalidOperationException("Una cuenta no tiene naturaleza."),
            r.Detalle.Debe ?? 0m, r.Detalle.Haber ?? 0m)
        {
            ClavePlan = r.Cuenta.ClavePlan ?? "",
            FolioFactura = string.IsNullOrWhiteSpace(r.Folio) ? null : r.Folio.Trim(),
            EsVenta = r.Asiento.FacturaVentaID.HasValue
        }).ToArray();
    }

    private static string ConceptoDiario(AsientoContable asiento, TipoPago? pago, string? activoComprado)
    {
        var nota = Regex.Replace(asiento.Descripcion ?? "", @"\s*\bfact\s*:\s*[0-9]+", "", RegexOptions.IgnoreCase).Trim();
        if (!asiento.FacturaCompraID.HasValue && !asiento.FacturaVentaID.HasValue)
            return nota;

        var automatico = Regex.IsMatch(nota,
            @"^(?:(?:Ingreso por )?Venta|Compra)(?:\s+(?:VT[0-9]+|COM[0-9]+|(?:VEN|COM)-[0-9a-f]{32}))?$",
            RegexOptions.IgnoreCase);
        if (nota.Length > 0 && !automatico) return nota;

        var concepto = asiento.FacturaVentaID.HasValue ? "Venta de mercadería"
            : string.IsNullOrWhiteSpace(activoComprado) ? "Compra de mercadería"
            : $"Compra de {activoComprado.ToLowerInvariant()}";
        return pago switch
        {
            TipoPago.Contado => $"{concepto} al contado",
            TipoPago.Credito => $"{concepto} a crédito",
            _ => concepto
        };
    }

    private static int OrdenLineaDiario(FilaDiario fila) => fila.EsVenta
        ? fila.ClavePlan switch
        {
            CatalogoContable.Caja or CatalogoContable.Clientes => 0,
            CatalogoContable.Ventas => 1,
            CatalogoContable.IsvDebitoFiscal => 2,
            CatalogoContable.CostoVentas => 3,
            CatalogoContable.Inventario => 4,
            _ => 5
        }
        : fila.Haber == 0m ? 0 : 1;

    /* Agrupa importes calculando saldos naturales. */
    private static IReadOnlyList<SaldoCuentaReporte> AgruparSaldos(IEnumerable<FilaDiario> diario) =>
        diario.GroupBy(f => new { f.CuentaContableID, f.CuentaCodigo, f.ClavePlan, f.CuentaNombre, f.TipoCuenta, f.Naturaleza })
            .Select(g => new SaldoCuentaReporte(g.Key.CuentaContableID, g.Key.CuentaCodigo, g.Key.ClavePlan, g.Key.CuentaNombre,
                g.Key.TipoCuenta, g.Key.Naturaleza, g.Sum(f => f.Debe), g.Sum(f => f.Haber),
                g.Key.Naturaleza == NaturalezaCuenta.Deudora ? g.Sum(f => f.Debe - f.Haber) : g.Sum(f => f.Haber - f.Debe)))
            .OrderBy(c => c.ClavePlan).ToArray();

    /* Valida orden cronológico del período. */
    private static void ValidarPeriodo(DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta) throw new ArgumentException("La fecha inicial debe ser anterior o igual a la final.");
    }

    /* Divide redondeando con base positiva. */
    private static decimal? Dividir(decimal numerador, decimal denominador, decimal factor = 1m) =>
        denominador > 0m ? decimal.Round(numerador / denominador * factor, 4) : null;

    /*
    Representa entradas y salidas cronológicas utilizadas para calcular existencias valorizadas.
    Atributos:
    - Fecha: Fecha correspondiente al movimiento registrado.
    - Codigo: Código identificador del registro asociado.
    - Id: Identificador secuencial del movimiento registrado.
    - Entrada: Cantidad incorporada al inventario disponible.
    - Salida: Cantidad retirada del inventario disponible.
    - Costo: Costo unitario del movimiento registrado.
    Métodos:
    Ninguno.
    */
    private sealed record MovimientoInventario(DateTime Fecha, ReferenciaDocumento Referencia, int Id, int Entrada, int Salida, decimal Costo);
}
