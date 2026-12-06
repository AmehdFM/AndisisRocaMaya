using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Gestiona cuentas, períodos y asientos contables derivados de operaciones comerciales.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
- CuentaCaja: Código contable del efectivo disponible.
- CuentaClientes: Código contable del crédito otorgado.
- CuentaInventario: Código contable del inventario disponible.
- CuentaIsvCompras: Código contable del impuesto acreditable.
- CuentaProveedores: Código contable del pasivo comercial.
- CuentaIsvVentas: Código contable del impuesto cobrado.
- CuentaVentas: Código contable del ingreso comercial.
- CuentaIntereses: Código contable del interés percibido.
- CuentaCostoVentas: Código contable del costo vendido.
Métodos:
- ContabilidadService(AppDbContext context): Inicializa contexto para operaciones contables.
- ObtenerCuentasAsync(): Lista cuentas ordenadas por código.
- CrearCuentaAsync(CuentaContable cuenta): Registra cuenta contable previamente validada.
- ActualizarCuentaAsync(CuentaContable cuenta): Actualiza cuenta preservando clasificación utilizada.
- ObtenerPeriodosAsync(): Lista períodos ordenados desde recientes.
- CrearPeriodoAsync(PeriodoContable periodo): Crea período validando fechas configuradas.
- CerrarPeriodoAsync(int periodoContableId): Cierra período contable previamente finalizado.
- RegistrarAsientoAsync(AsientoContable asiento, IReadOnlyList<AsientoContableDetalle> detalles): Registra asiento validando equilibrio contable.
- RegistrarCompraAsync(int facturaCompraId): Contabiliza compra distribuyendo importes correspondientes.
- RegistrarVentaAsync(int facturaVentaId): Contabiliza venta incluyendo costos asociados.
- RegistrarAbonoAsync(int abonoCreditoId): Contabiliza abono distribuyendo importes correspondientes.
- RegistrarMovimientoCajaAsync(int movimientoCajaId): Obtiene asiento correspondiente al movimiento.
- AgregarDetalleAsync(List<AsientoContableDetalle> detalles, string codigo, decimal debe, decimal haber): Agrega detalle validando cuenta sistémica.
- ValidarCuentaAsync(CuentaContable cuenta): Valida clasificación y jerarquía contable.
*/
public class ContabilidadService : IContabilidadService
{
    private readonly AppDbContext _context;

    public const string CuentaCaja = "1101";
    public const string CuentaClientes = "1102";
    public const string CuentaInventario = "1103";
    public const string CuentaIsvCompras = "1104";
    public const string CuentaProveedores = "2101";
    public const string CuentaIsvVentas = "2102";
    public const string CuentaVentas = "4101";
    public const string CuentaIntereses = "4102";
    public const string CuentaCostoVentas = "5101";

    /* Inicializa contexto para operaciones contables. */
    public ContabilidadService(AppDbContext context)
    {
        _context = context;
    }

    /* Lista cuentas ordenadas por código. */
    public async Task<IReadOnlyList<CuentaContable>> ObtenerCuentasAsync() =>
        await _context.CuentaContable.AsNoTracking().OrderBy(c => c.CuentaContableCodigo).ToListAsync();

    public async Task<IReadOnlyList<CuentaContable>> ObtenerCuentasConMovimientosAsync(DateOnly hasta)
    {
        var corte = hasta.ToDateTime(TimeOnly.MaxValue);
        var movimientos = from detalle in _context.AsientoContableDetalle
                          join asiento in _context.AsientoContable on detalle.AsientoContableID equals asiento.AsientoContableID
                          where asiento.Fecha <= corte && ((double)(detalle.Debe ?? 0m) != 0d || (double)(detalle.Haber ?? 0m) != 0d)
                          select detalle.CuentaContableID;
        return await _context.CuentaContable.AsNoTracking()
            .Where(cuenta => movimientos.Contains(cuenta.CuentaContableID))
            .OrderBy(cuenta => cuenta.CuentaContableCodigo).ToListAsync();
    }

    /* Registra cuenta contable previamente validada. */
    public async Task<CuentaContable> CrearCuentaAsync(CuentaContable cuenta)
    {
        if (cuenta.CuentaContableID != 0) throw new ArgumentException("La cuenta ya tiene un identificador.");
        await ValidarCuentaAsync(cuenta);
        cuenta.Activa ??= true;
        cuenta.EsCuentaSistema ??= false;
        _context.CuentaContable.Add(cuenta);
        await _context.SaveChangesAsync();
        return cuenta;
    }

    /* Actualiza cuenta preservando clasificación utilizada. */
    public async Task<CuentaContable> ActualizarCuentaAsync(CuentaContable cuenta)
    {
        await ValidarCuentaAsync(cuenta);
        var actual = await _context.CuentaContable.FindAsync(cuenta.CuentaContableID)
            ?? throw new InvalidOperationException("Cuenta no encontrada.");
        var tieneMovimientos = await _context.AsientoContableDetalle.AnyAsync(d => d.CuentaContableID == cuenta.CuentaContableID);
        if ((tieneMovimientos || actual.EsCuentaSistema == true)
            && (actual.CuentaContableCodigo != cuenta.CuentaContableCodigo || actual.TipoCuenta != cuenta.TipoCuenta
                || actual.Naturaleza != cuenta.Naturaleza || actual.EsCuentaSistema != cuenta.EsCuentaSistema))
            throw new InvalidOperationException("No cambies la clasificación o código de una cuenta utilizada o de sistema.");
        actual.Nombre = cuenta.Nombre;
        actual.CuentaContableCodigo = cuenta.CuentaContableCodigo;
        actual.CuentaPadreID = cuenta.CuentaPadreID;
        actual.TipoCuenta = cuenta.TipoCuenta;
        actual.Naturaleza = cuenta.Naturaleza;
        actual.EsCuentaSistema = cuenta.EsCuentaSistema;
        actual.Activa = cuenta.Activa;
        await _context.SaveChangesAsync();
        return actual;
    }

    /* Lista períodos ordenados desde recientes. */
    public async Task<IReadOnlyList<PeriodoContable>> ObtenerPeriodosAsync() =>
        await _context.PeriodoContable.AsNoTracking().OrderByDescending(p => p.FechaInicio).ToListAsync();

    /* Crea período validando fechas configuradas. */
    public Task<PeriodoContable> CrearPeriodoAsync(PeriodoContable periodo) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (periodo.PeriodoContableID != 0 || periodo.FechaInicio is null || periodo.FechaFin is null
                || periodo.FechaInicio > periodo.FechaFin)
                throw new ArgumentException("Indica un período nuevo con fechas válidas.");
            var configuracion = await _context.Configuracion.AsNoTracking().SingleOrDefaultAsync()
                ?? throw new InvalidOperationException("Primero registra la configuración.");
            var meses = configuracion.TipoPeriodoContable switch
            {
                TipoPeriodoContable.Mensual => 1,
                TipoPeriodoContable.Trimestral => 3,
                TipoPeriodoContable.Semestral => 6,
                TipoPeriodoContable.Anual => 12,
                _ => throw new InvalidOperationException("Configura el tipo de período contable.")
            };
            var inicio = periodo.FechaInicio.Value;
            if (inicio.Day != 1 || (inicio.Month - 1) % meses != 0 || periodo.FechaFin != inicio.AddMonths(meses).AddDays(-1))
                throw new ArgumentException("Las fechas no corresponden al tipo de período configurado.");
            if (await _context.PeriodoContable.AnyAsync(p => p.FechaInicio <= periodo.FechaFin && p.FechaFin >= periodo.FechaInicio))
                throw new InvalidOperationException("El período se superpone con uno existente.");
            periodo.PeriodoContableCodigo = string.IsNullOrWhiteSpace(periodo.PeriodoContableCodigo)
                ? $"PER-{inicio:yyyyMMdd}" : periodo.PeriodoContableCodigo.Trim();
            if (await _context.PeriodoContable.AnyAsync(p => p.PeriodoContableCodigo == periodo.PeriodoContableCodigo))
                throw new InvalidOperationException("El código del período ya existe.");
            periodo.Anio = inicio.Year;
            periodo.Mes = inicio.Month;
            periodo.Estado = EstadoPeriodoContable.Abierto;
            _context.PeriodoContable.Add(periodo);
            await _context.SaveChangesAsync();
            return periodo;
        });

    /* Cierra período contable previamente finalizado. */
    public async Task CerrarPeriodoAsync(int periodoContableId)
    {
        var periodo = await _context.PeriodoContable.FindAsync(periodoContableId)
            ?? throw new InvalidOperationException("Período no encontrado.");
        if (periodo.Estado != EstadoPeriodoContable.Abierto)
            throw new InvalidOperationException("El período ya está cerrado.");
        if (periodo.FechaFin is null || periodo.FechaFin >= DateOnly.FromDateTime(DateTime.Today))
            throw new InvalidOperationException("El período debe haber finalizado antes de cerrarlo.");
        periodo.Estado = EstadoPeriodoContable.Cerrado;
        await _context.SaveChangesAsync();
    }

    /* Registra asiento validando equilibrio contable. */
    public Task<AsientoContable> RegistrarAsientoAsync(AsientoContable asiento, IReadOnlyList<AsientoContableDetalle> detalles) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (asiento.AsientoContableID != 0 || detalles.Count < 2 || string.IsNullOrWhiteSpace(asiento.Descripcion))
                throw new ArgumentException("El asiento debe ser nuevo, tener descripción y al menos dos detalles.");
            asiento.Fecha ??= DateTime.Now;
            if (asiento.Fecha > DateTime.Now) throw new ArgumentException("El asiento no puede tener una fecha futura.");
            var fecha = DateOnly.FromDateTime(asiento.Fecha.Value);
            var periodo = await _context.PeriodoContable.SingleOrDefaultAsync(p => p.FechaInicio <= fecha && p.FechaFin >= fecha)
                ?? throw new InvalidOperationException("No existe un período contable para esta fecha.");
            if (periodo.Estado != EstadoPeriodoContable.Abierto)
                throw new InvalidOperationException("El período contable está cerrado.");
            if (asiento.PeriodoContableID.HasValue && asiento.PeriodoContableID != periodo.PeriodoContableID)
                throw new ArgumentException("El período no corresponde a la fecha del asiento.");
            var referencias = (asiento.FacturaVentaID.HasValue ? 1 : 0) + (asiento.FacturaCompraID.HasValue ? 1 : 0)
                + (asiento.AbonoCreditoID.HasValue ? 1 : 0) + (asiento.MovimientoCajaID.HasValue ? 1 : 0);
            if (referencias > 1) throw new ArgumentException("El asiento solo puede tener un documento de origen.");
            if (asiento.FacturaVentaID is int ventaId && !await _context.FacturaVenta.AnyAsync(f => f.FacturaVentaID == ventaId))
                throw new InvalidOperationException("La venta de origen no existe.");
            if (asiento.FacturaCompraID is int compraId && !await _context.FacturaCompra.AnyAsync(f => f.FacturaCompraID == compraId))
                throw new InvalidOperationException("La compra de origen no existe.");
            if (asiento.AbonoCreditoID is int abonoId && !await _context.AbonoCredito.AnyAsync(a => a.AbonoCreditoID == abonoId))
                throw new InvalidOperationException("El abono de origen no existe.");
            if (asiento.MovimientoCajaID is int movimientoId)
            {
                var movimiento = await _context.MovimientoCaja.AsNoTracking().SingleOrDefaultAsync(m => m.MovimientoCajaID == movimientoId)
                    ?? throw new InvalidOperationException("El movimiento de origen no existe.");
                if (movimiento.FacturaCompraID.HasValue || movimiento.FacturaVentaID.HasValue || movimiento.AbonoCreditoID.HasValue)
                    throw new ArgumentException("Contabiliza este movimiento mediante su factura o abono para evitar duplicidades.");
                var cuentaCaja = await _context.CuentaContable.AsNoTracking().SingleOrDefaultAsync(c => c.CuentaContableCodigo == CuentaCaja)
                    ?? throw new InvalidOperationException("Configura la cuenta de caja.");
                var efectoCaja = detalles.Where(d => d.CuentaContableID == cuentaCaja.CuentaContableID)
                    .Sum(d => (d.Debe ?? 0m) - (d.Haber ?? 0m));
                var importe = movimiento.TipoMovimiento == TipoMovimientoCaja.Ingreso ? movimiento.Monto : -movimiento.Monto;
                if (efectoCaja != importe || asiento.Fecha != movimiento.Fecha)
                    throw new ArgumentException("El asiento debe reflejar el monto y fecha del movimiento de caja.");
            }
            if (await _context.AsientoContable.AnyAsync(a =>
                (asiento.FacturaVentaID.HasValue && a.FacturaVentaID == asiento.FacturaVentaID)
                || (asiento.FacturaCompraID.HasValue && a.FacturaCompraID == asiento.FacturaCompraID)
                || (asiento.AbonoCreditoID.HasValue && a.AbonoCreditoID == asiento.AbonoCreditoID)
                || (asiento.MovimientoCajaID.HasValue && a.MovimientoCajaID == asiento.MovimientoCajaID)))
                throw new InvalidOperationException("El documento ya tiene un asiento contable.");
            foreach (var detalle in detalles)
            {
                if (detalle.AsientoContableDetalleID != 0 || detalle.AsientoContableID.HasValue)
                    throw new ArgumentException("Los detalles del asiento deben ser nuevos.");
                detalle.Debe ??= 0m;
                detalle.Haber ??= 0m;
                if (detalle.Debe < 0 || detalle.Haber < 0 || (detalle.Debe > 0) == (detalle.Haber > 0))
                    throw new ArgumentException("Cada detalle debe tener un importe positivo solo en debe o haber.");
                if (decimal.Round(detalle.Debe.Value, 2) != detalle.Debe || decimal.Round(detalle.Haber.Value, 2) != detalle.Haber)
                    throw new ArgumentException("Los importes contables deben tener hasta dos decimales.");
                var cuenta = await _context.CuentaContable.FindAsync(detalle.CuentaContableID)
                    ?? throw new InvalidOperationException("Cuenta contable no encontrada.");
                if (cuenta.Activa != true) throw new InvalidOperationException("La cuenta contable está inactiva.");
            }
            if (detalles.Sum(d => d.Debe ?? 0m) != detalles.Sum(d => d.Haber ?? 0m))
                throw new ArgumentException("La suma del debe debe coincidir con la suma del haber.");
            asiento.PeriodoContableID = periodo.PeriodoContableID;
            asiento.AsientoContableCodigo = string.IsNullOrWhiteSpace(asiento.AsientoContableCodigo)
                ? $"ASI-{Guid.NewGuid():N}" : asiento.AsientoContableCodigo.Trim();
            if (await _context.AsientoContable.AnyAsync(a => a.AsientoContableCodigo == asiento.AsientoContableCodigo))
                throw new InvalidOperationException("El código del asiento ya existe.");
            _context.AsientoContable.Add(asiento);
            await _context.SaveChangesAsync();
            foreach (var detalle in detalles)
            {
                detalle.AsientoContableID = asiento.AsientoContableID;
                _context.AsientoContableDetalle.Add(detalle);
            }
            await _context.SaveChangesAsync();
            return asiento;
        });

    /* Contabiliza compra distribuyendo importes correspondientes. */
    public async Task<AsientoContable> RegistrarCompraAsync(int facturaCompraId)
    {
        var factura = await _context.FacturaCompra.AsNoTracking().SingleOrDefaultAsync(f => f.FacturaCompraID == facturaCompraId)
            ?? throw new InvalidOperationException("Compra no encontrada.");
        var detalles = new List<AsientoContableDetalle>();
        await AgregarDetalleAsync(detalles, CuentaInventario, factura.Subtotal ?? 0m, 0m);
        await AgregarDetalleAsync(detalles, CuentaIsvCompras, factura.Impuesto ?? 0m, 0m);
        await AgregarDetalleAsync(detalles, factura.TipoPago == TipoPago.Contado ? CuentaCaja : CuentaProveedores, 0m, factura.Total ?? 0m);
        return await RegistrarAsientoAsync(new AsientoContable
        {
            FacturaCompraID = facturaCompraId, Fecha = factura.Fecha,
            Descripcion = $"Compra {factura.FacturaCompraCodigo}"
        }, detalles);
    }

    /* Contabiliza venta incluyendo costos asociados. */
    public async Task<AsientoContable> RegistrarVentaAsync(int facturaVentaId)
    {
        var factura = await _context.FacturaVenta.AsNoTracking().SingleOrDefaultAsync(f => f.FacturaVentaID == facturaVentaId)
            ?? throw new InvalidOperationException("Venta no encontrada.");
        var lineas = await _context.FacturaVentaDetalle.AsNoTracking().Where(d => d.FacturaVentaID == facturaVentaId).ToListAsync();
        var costo = decimal.Round(lineas.Sum(d => (d.Cantidad ?? 0) * (d.CostoUnitario ?? 0m)), 2);
        var detalles = new List<AsientoContableDetalle>();
        await AgregarDetalleAsync(detalles, factura.TipoPago == TipoPago.Contado ? CuentaCaja : CuentaClientes, factura.Total ?? 0m, 0m);
        await AgregarDetalleAsync(detalles, CuentaVentas, 0m, factura.Subtotal ?? 0m);
        await AgregarDetalleAsync(detalles, CuentaIsvVentas, 0m, factura.Impuesto ?? 0m);
        await AgregarDetalleAsync(detalles, CuentaCostoVentas, costo, 0m);
        await AgregarDetalleAsync(detalles, CuentaInventario, 0m, costo);
        return await RegistrarAsientoAsync(new AsientoContable
        {
            FacturaVentaID = facturaVentaId, Fecha = factura.Fecha,
            Descripcion = $"Venta {factura.FacturaVentaCodigo}"
        }, detalles);
    }

    /* Contabiliza abono distribuyendo importes correspondientes. */
    public async Task<AsientoContable> RegistrarAbonoAsync(int abonoCreditoId)
    {
        var abono = await _context.AbonoCredito.AsNoTracking().SingleOrDefaultAsync(a => a.AbonoCreditoID == abonoCreditoId)
            ?? throw new InvalidOperationException("Abono no encontrado.");
        var detalles = new List<AsientoContableDetalle>();
        await AgregarDetalleAsync(detalles, CuentaCaja, abono.MontoTotal ?? 0m, 0m);
        await AgregarDetalleAsync(detalles, CuentaClientes, 0m, abono.AbonoCapital ?? 0m);
        await AgregarDetalleAsync(detalles, CuentaIntereses, 0m, abono.AbonoInteres ?? 0m);
        return await RegistrarAsientoAsync(new AsientoContable
        {
            AbonoCreditoID = abonoCreditoId, Fecha = abono.Fecha,
            Descripcion = $"Abono {abonoCreditoId} a crédito {abono.CreditoID}"
        }, detalles);
    }

    /* Obtiene asiento correspondiente al movimiento. */
    public async Task<AsientoContable> RegistrarMovimientoCajaAsync(int movimientoCajaId)
    {
        var movimiento = await _context.MovimientoCaja.AsNoTracking().SingleOrDefaultAsync(m => m.MovimientoCajaID == movimientoCajaId)
            ?? throw new InvalidOperationException("Movimiento de caja no encontrado.");
        if (movimiento.FacturaVentaID is int ventaId)
            return await _context.AsientoContable.AsNoTracking().SingleOrDefaultAsync(a => a.FacturaVentaID == ventaId)
                ?? await RegistrarVentaAsync(ventaId);
        if (movimiento.FacturaCompraID is int compraId)
            return await _context.AsientoContable.AsNoTracking().SingleOrDefaultAsync(a => a.FacturaCompraID == compraId)
                ?? await RegistrarCompraAsync(compraId);
        if (movimiento.AbonoCreditoID is int abonoId)
            return await _context.AsientoContable.AsNoTracking().SingleOrDefaultAsync(a => a.AbonoCreditoID == abonoId)
                ?? await RegistrarAbonoAsync(abonoId);
        return await _context.AsientoContable.AsNoTracking().SingleOrDefaultAsync(a => a.MovimientoCajaID == movimientoCajaId)
            ?? throw new InvalidOperationException("Registra el asiento de este movimiento con sus cuentas mediante RegistrarAsientoAsync.");
    }

    /* Agrega detalle validando cuenta sistémica. */
    private async Task AgregarDetalleAsync(List<AsientoContableDetalle> detalles, string codigo, decimal debe, decimal haber)
    {
        if (debe == 0m && haber == 0m) return;
        var cuenta = await _context.CuentaContable.AsNoTracking().SingleOrDefaultAsync(c => c.CuentaContableCodigo == codigo)
            ?? throw new InvalidOperationException($"Configura la cuenta de sistema {codigo} antes de registrar operaciones.");
        if (cuenta.EsCuentaSistema != true || cuenta.Activa != true)
            throw new InvalidOperationException($"La cuenta {codigo} debe estar activa y marcada como cuenta de sistema.");
        var tipoEsperado = codigo switch
        {
            CuentaCaja or CuentaClientes or CuentaInventario or CuentaIsvCompras => TipoCuenta.Activo,
            CuentaProveedores or CuentaIsvVentas => TipoCuenta.Pasivo,
            CuentaVentas or CuentaIntereses => TipoCuenta.Ingreso,
            CuentaCostoVentas => TipoCuenta.Costo,
            _ => throw new InvalidOperationException("Código de cuenta de sistema desconocido.")
        };
        var naturalezaEsperada = tipoEsperado is TipoCuenta.Activo or TipoCuenta.Costo
            ? NaturalezaCuenta.Deudora : NaturalezaCuenta.Acreedora;
        if (cuenta.TipoCuenta != tipoEsperado || cuenta.Naturaleza != naturalezaEsperada)
            throw new InvalidOperationException($"La clasificación o naturaleza de la cuenta {codigo} no es válida.");
        detalles.Add(new AsientoContableDetalle { CuentaContableID = cuenta.CuentaContableID, Debe = debe, Haber = haber });
    }

    /* Valida clasificación y jerarquía contable. */
    private async Task ValidarCuentaAsync(CuentaContable cuenta)
    {
        cuenta.Nombre = cuenta.Nombre?.Trim();
        cuenta.CuentaContableCodigo = cuenta.CuentaContableCodigo?.Trim();
        if (string.IsNullOrWhiteSpace(cuenta.Nombre) || string.IsNullOrWhiteSpace(cuenta.CuentaContableCodigo))
            throw new ArgumentException("El código y nombre de la cuenta son obligatorios.");
        if (cuenta.TipoCuenta is not TipoCuenta tipo || !Enum.IsDefined(tipo)
            || cuenta.Naturaleza is not NaturalezaCuenta naturaleza || !Enum.IsDefined(naturaleza))
            throw new ArgumentException("La clasificación y naturaleza de la cuenta no son válidas.");
        if (await _context.CuentaContable.AnyAsync(c => c.CuentaContableID != cuenta.CuentaContableID && c.CuentaContableCodigo == cuenta.CuentaContableCodigo))
            throw new InvalidOperationException("El código de cuenta ya existe.");
        TipoCuenta? tipoSistema = cuenta.CuentaContableCodigo switch
        {
            CuentaCaja or CuentaClientes or CuentaInventario or CuentaIsvCompras => TipoCuenta.Activo,
            CuentaProveedores or CuentaIsvVentas => TipoCuenta.Pasivo,
            CuentaVentas or CuentaIntereses => TipoCuenta.Ingreso,
            CuentaCostoVentas => TipoCuenta.Costo,
            _ => null
        };
        if (tipoSistema.HasValue)
        {
            var naturalezaSistema = tipoSistema is TipoCuenta.Activo or TipoCuenta.Costo
                ? NaturalezaCuenta.Deudora : NaturalezaCuenta.Acreedora;
            if (cuenta.EsCuentaSistema != true || tipo != tipoSistema || naturaleza != naturalezaSistema)
                throw new ArgumentException("La cuenta de sistema debe tener su clasificación y naturaleza correspondientes.");
        }
        var padreId = cuenta.CuentaPadreID;
        var visitadas = new HashSet<int>();
        while (padreId.HasValue)
        {
            if (padreId == cuenta.CuentaContableID || !visitadas.Add(padreId.Value))
                throw new ArgumentException("La jerarquía de cuentas no puede contener ciclos.");
            var padre = await _context.CuentaContable.AsNoTracking().SingleOrDefaultAsync(c => c.CuentaContableID == padreId)
                ?? throw new InvalidOperationException("La cuenta padre no existe.");
            if (padre.TipoCuenta != cuenta.TipoCuenta)
                throw new ArgumentException("La cuenta padre debe tener la misma clasificación.");
            padreId = padre.CuentaPadreID;
        }
    }
}
