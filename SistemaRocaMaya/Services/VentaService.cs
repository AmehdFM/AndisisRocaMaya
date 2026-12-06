using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Registra ventas integrando inventario, créditos, caja y contabilización comercial automática.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
- _inventarioService: Servicio responsable del inventario comercial.
- _creditoService: Servicio responsable del financiamiento comercial.
- _cajaService: Servicio responsable del efectivo operativo.
- _contabilidadService: Servicio responsable del registro contable.
Métodos:
- VentaService(AppDbContext context, IInventarioService inventarioService, ICreditoService creditoService, ICajaService cajaService, IContabilidadService contabilidadService): Conecta servicios coordinadores de ventas.
- ObtenerPorIdAsync(int facturaVentaId): Consulta ventas mediante identificador único.
- ObtenerDetalleAsync(int facturaVentaId): Consulta detalles ordenados por factura.
- ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta): Consulta facturas dentro del período.
- RegistrarAsync(FacturaVenta factura, IReadOnlyList<FacturaVentaDetalle> detalles, Credito? credito = null): Registra venta coordinando operaciones asociadas.
*/
public class VentaService : IVentaService
{
    private readonly AppDbContext _context;
    private readonly IInventarioService _inventarioService;
    private readonly ICreditoService _creditoService;
    private readonly ICajaService _cajaService;
    private readonly IContabilidadService _contabilidadService;

    /* Conecta servicios coordinadores de ventas. */
    public VentaService(AppDbContext context, IInventarioService inventarioService,
        ICreditoService creditoService, ICajaService cajaService, IContabilidadService contabilidadService)
    {
        _context = context;
        _inventarioService = inventarioService;
        _creditoService = creditoService;
        _cajaService = cajaService;
        _contabilidadService = contabilidadService;
    }

    /* Consulta ventas mediante identificador único. */
    public Task<FacturaVenta?> ObtenerPorIdAsync(int facturaVentaId) =>
        _context.FacturaVenta.AsNoTracking().SingleOrDefaultAsync(f => f.FacturaVentaID == facturaVentaId);

    /* Consulta detalles ordenados por factura. */
    public async Task<IReadOnlyList<FacturaVentaDetalle>> ObtenerDetalleAsync(int facturaVentaId) =>
        await _context.FacturaVentaDetalle.AsNoTracking().Where(d => d.FacturaVentaID == facturaVentaId)
            .OrderBy(d => d.FacturaVentaDetalleID).ToListAsync();

    /* Consulta facturas dentro del período. */
    public async Task<IReadOnlyList<FacturaVenta>> ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta) throw new ArgumentException("El período no es válido.");
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.ToDateTime(TimeOnly.MaxValue);
        return await _context.FacturaVenta.AsNoTracking().Where(f => f.Fecha >= inicio && f.Fecha <= fin)
            .OrderByDescending(f => f.Fecha).ToListAsync();
    }

    /* Registra venta coordinando operaciones asociadas. */
    public Task<FacturaVenta> RegistrarAsync(FacturaVenta factura, IReadOnlyList<FacturaVentaDetalle> detalles, Credito? credito = null) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (factura.FacturaVentaID != 0 || detalles.Count == 0)
                throw new ArgumentException("La venta debe ser nueva y contener productos.");
            if (factura.TipoPago is not TipoPago tipo || !Enum.IsDefined(tipo))
                throw new ArgumentException("Selecciona un tipo de pago válido.");
            if (tipo == TipoPago.Credito && (credito is null || factura.ClienteID is null))
                throw new ArgumentException("Las ventas a crédito requieren cliente y datos del crédito.");
            if (tipo == TipoPago.Contado && credito is not null)
                throw new ArgumentException("Una venta al contado no puede generar un crédito.");
            if (factura.ClienteID.HasValue && !await _context.Cliente.AnyAsync(c => c.ClienteID == factura.ClienteID))
                throw new InvalidOperationException("El cliente no existe.");
            factura.Fecha ??= DateTime.Now;
            if (factura.Fecha > DateTime.Now) throw new ArgumentException("La venta no puede tener una fecha futura.");
            var sesion = await _cajaService.ObtenerSesionAbiertaAsync()
                ?? throw new InvalidOperationException("Abre la caja antes de registrar ventas.");
            var apertura = sesion.Fecha!.Value.ToDateTime(sesion.HoraApertura!.Value);
            if (factura.Fecha < apertura) throw new ArgumentException("La venta debe pertenecer a la sesión abierta.");
            var codigo = factura.FacturaVentaCodigo?.Trim();
            if (string.IsNullOrEmpty(codigo)) codigo = await GenerarCodigoAsync(factura.Fecha.Value);
            var esCodigoDiario = CodigoVenta.EsDiario(codigo);
            if (esCodigoDiario) codigo = codigo.ToLowerInvariant();
            if (await _context.FacturaVenta.AnyAsync(f => esCodigoDiario
                ? f.FacturaVentaCodigo != null && f.FacturaVentaCodigo.ToLower() == codigo
                : f.FacturaVentaCodigo == codigo))
                throw new InvalidOperationException("El código de venta ya existe.");
            factura.FacturaVentaCodigo = codigo;
            foreach (var detalle in detalles)
            {
                if (detalle.FacturaVentaDetalleID != 0 || detalle.FacturaVentaID.HasValue || detalle.ProductoID is null
                    || detalle.Cantidad is null or <= 0 || detalle.PrecioUnitario is null or <= 0)
                    throw new ArgumentException("Los detalles deben ser nuevos, con producto, cantidad y precio positivos.");
                detalle.Impuesto ??= 0m;
                if (detalle.Impuesto < 0 || decimal.Round(detalle.Impuesto.Value, 2) != detalle.Impuesto
                    || decimal.Round(detalle.PrecioUnitario.Value, 2) != detalle.PrecioUnitario)
                    throw new ArgumentException("El precio e impuesto deben tener hasta dos decimales y no ser negativos.");
            }
            foreach (var grupo in detalles.GroupBy(d => d.ProductoID!.Value))
            {
                await _inventarioService.ValidarDisponibilidadAsync(grupo.Key, grupo.Sum(d => d.Cantidad!.Value));
                var compraPosterior = await (from d in _context.FacturaCompraDetalle
                                             join f in _context.FacturaCompra on d.FacturaCompraID equals f.FacturaCompraID
                                             where d.ProductoID == grupo.Key && f.Fecha > factura.Fecha
                                             select d.FacturaCompraDetalleID).AnyAsync();
                var ventaPosterior = await (from d in _context.FacturaVentaDetalle
                                            join f in _context.FacturaVenta on d.FacturaVentaID equals f.FacturaVentaID
                                            where d.ProductoID == grupo.Key && f.Fecha > factura.Fecha
                                            select d.FacturaVentaDetalleID).AnyAsync();
                if (compraPosterior || ventaPosterior)
                    throw new InvalidOperationException("La fecha de venta alteraría el orden de los movimientos de inventario.");
            }
            var lineas = new List<FacturaVentaDetalle>();
            foreach (var detalle in detalles)
            {
                var consumos = await _inventarioService.ConsumirPepsAsync(detalle.ProductoID!.Value, detalle.Cantidad!.Value);
                var impuestoPendiente = detalle.Impuesto!.Value;
                for (var i = 0; i < consumos.Count; i++)
                {
                    var consumo = consumos[i];
                    var impuesto = i == consumos.Count - 1 ? impuestoPendiente
                        : Math.Min(impuestoPendiente, decimal.Round(detalle.Impuesto.Value * consumo.Cantidad / detalle.Cantidad.Value, 2));
                    impuestoPendiente -= impuesto;
                    lineas.Add(new FacturaVentaDetalle
                    {
                        ProductoID = detalle.ProductoID,
                        Cantidad = consumo.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        CostoUnitario = consumo.CostoUnitario,
                        Impuesto = impuesto,
                        Subtotal = decimal.Round(consumo.Cantidad * detalle.PrecioUnitario!.Value, 2)
                    });
                }
            }
            factura.Subtotal = lineas.Sum(d => d.Subtotal ?? 0m);
            factura.Impuesto = lineas.Sum(d => d.Impuesto ?? 0m);
            factura.Total = factura.Subtotal + factura.Impuesto;
            _context.FacturaVenta.Add(factura);
            await _context.SaveChangesAsync();
            foreach (var linea in lineas)
            {
                linea.FacturaVentaID = factura.FacturaVentaID;
                _context.FacturaVentaDetalle.Add(linea);
            }
            await _context.SaveChangesAsync();
            if (tipo == TipoPago.Credito)
            {
                credito!.FacturaVentaID = factura.FacturaVentaID;
                await _creditoService.CrearAsync(credito);
            }
            else
                await _cajaService.RegistrarMovimientoAsync(new MovimientoCaja
                {
                    FacturaVentaID = factura.FacturaVentaID,
                    TipoMovimiento = TipoMovimientoCaja.Ingreso,
                    Concepto = $"Venta {factura.FacturaVentaCodigo}",
                    Monto = factura.Total,
                    Fecha = factura.Fecha
                });
            await _contabilidadService.RegistrarVentaAsync(factura.FacturaVentaID);
            return factura;
        });

    private async Task<string> GenerarCodigoAsync(DateTime fecha)
    {
        var prefijo = CodigoVenta.Prefijo(fecha);
        // Esta consulta y el registro se ejecutan en la misma transacción de escritura.
        var existentes = await _context.FacturaVenta
            .Where(f => f.FacturaVentaCodigo != null && f.FacturaVentaCodigo.ToLower().StartsWith(prefijo)
                && f.FacturaVentaCodigo.Length == prefijo.Length + CodigoVenta.LongitudConsecutivo)
            .Select(f => f.FacturaVentaCodigo!).ToListAsync();

        var ultimo = 0;
        foreach (var codigo in existentes)
        {
            if (CodigoVenta.TryLeerConsecutivo(codigo, prefijo, out var numero))
                ultimo = Math.Max(ultimo, numero);
        }

        if (ultimo == CodigoVenta.UltimoConsecutivo)
            throw new InvalidOperationException("Se alcanzó el límite de 9,999 ventas para esta fecha.");

        return CodigoVenta.Formatear(prefijo, ultimo + 1);
    }
}
