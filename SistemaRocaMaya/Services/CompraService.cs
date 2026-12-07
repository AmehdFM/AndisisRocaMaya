using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Registra compras coordinando inventario, movimientos monetarios y sus asientos contables.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
- _inventarioService: Servicio responsable del inventario comercial.
- _cajaService: Servicio responsable del efectivo operativo.
- _contabilidadService: Servicio responsable del registro contable.
- _productoService: Servicio responsable de los precios del catálogo.
Métodos:
- CompraService: Conecta compras con sus dependencias.
- ObtenerPorIdAsync(int facturaCompraId): Consulta compras mediante identificador único.
- ObtenerDetalleAsync(int facturaCompraId): Consulta detalles ordenados por factura.
- ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta): Consulta facturas dentro del período.
- ObtenerPorProveedorAsync(int proveedorId, DateOnly desde, DateOnly hasta): Filtra compras del proveedor seleccionado.
- RegistrarAsync: Registra la compra y los cambios de precio de sus productos.
*/
public class CompraService : ICompraService
{
    private readonly AppDbContext _context;
    private readonly IInventarioService _inventarioService;
    private readonly ICajaService _cajaService;
    private readonly IContabilidadService _contabilidadService;
    private readonly IProductoService _productoService;

    /* Conecta compras con sus dependencias. */
    public CompraService(AppDbContext context, IInventarioService inventarioService,
        ICajaService cajaService, IContabilidadService contabilidadService, IProductoService productoService)
    {
        _context = context;
        _inventarioService = inventarioService;
        _cajaService = cajaService;
        _contabilidadService = contabilidadService;
        _productoService = productoService;
    }

    /* Consulta compras mediante identificador único. */
    public Task<FacturaCompra?> ObtenerPorIdAsync(int facturaCompraId) =>
        _context.FacturaCompra.AsNoTracking().SingleOrDefaultAsync(f => f.FacturaCompraID == facturaCompraId);

    /* Consulta detalles ordenados por factura. */
    public async Task<IReadOnlyList<FacturaCompraDetalle>> ObtenerDetalleAsync(int facturaCompraId) =>
        await _context.FacturaCompraDetalle.AsNoTracking().Where(d => d.FacturaCompraID == facturaCompraId)
            .OrderBy(d => d.FacturaCompraDetalleID).ToListAsync();

    /* Consulta facturas dentro del período. */
    public async Task<IReadOnlyList<FacturaCompra>> ObtenerPorPeriodoAsync(DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta) throw new ArgumentException("El período no es válido.");
        var inicio = desde.ToDateTime(TimeOnly.MinValue);
        var fin = hasta.ToDateTime(TimeOnly.MaxValue);
        return await _context.FacturaCompra.AsNoTracking().Where(f => f.Fecha >= inicio && f.Fecha <= fin)
            .OrderByDescending(f => f.Fecha).ToListAsync();
    }

    /* Filtra compras del proveedor seleccionado. */
    public async Task<IReadOnlyList<FacturaCompra>> ObtenerPorProveedorAsync(int proveedorId, DateOnly desde, DateOnly hasta)
    {
        var compras = await ObtenerPorPeriodoAsync(desde, hasta);
        return compras.Where(f => f.ProveedorID == proveedorId).ToArray();
    }

    /* Registra compra coordinando operaciones asociadas. */
    public Task<FacturaCompra> RegistrarAsync(FacturaCompra factura, IReadOnlyList<FacturaCompraDetalle> detalles,
        IReadOnlyDictionary<int, decimal>? preciosVenta = null) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (factura.FacturaCompraID != 0 || detalles.Count == 0)
                throw new ArgumentException("La compra debe ser nueva y contener productos.");
            if (preciosVenta is { Count: > 0 })
            {
                var productosComprados = detalles.Select(detalle => detalle.ProductoID).ToHashSet();
                if (preciosVenta.Keys.Any(id => !productosComprados.Contains(id)))
                    throw new ArgumentException("Solo se puede cambiar el precio de los productos incluidos en la compra.");
            }
            if (factura.TipoPago is not TipoPago tipo || !Enum.IsDefined(tipo))
                throw new ArgumentException("Selecciona un tipo de pago válido.");
            if (!await _context.Proveedor.AnyAsync(p => p.ProveedorID == factura.ProveedorID))
                throw new InvalidOperationException("Selecciona un proveedor registrado.");
            factura.Fecha ??= DateTime.Now;
            if (factura.Fecha > DateTime.Now) throw new ArgumentException("La compra no puede tener una fecha futura.");
            factura.FacturaCompraCodigo = string.IsNullOrWhiteSpace(factura.FacturaCompraCodigo)
                ? await GeneradorCodigoRegistro.GenerarAsync(
                    _context.FacturaCompra.Select(e => e.FacturaCompraCodigo), CodigoRegistro.Compra, DateOnly.FromDateTime(factura.Fecha.Value))
                : factura.FacturaCompraCodigo.Trim();
            var codigoInterno = CodigoRegistro.EsMensual(factura.FacturaCompraCodigo, CodigoRegistro.Compra);
            if (codigoInterno) factura.FacturaCompraCodigo = factura.FacturaCompraCodigo.ToLowerInvariant();
            if (await _context.FacturaCompra.AnyAsync(f => codigoInterno
                ? f.FacturaCompraCodigo != null && f.FacturaCompraCodigo.ToLower() == factura.FacturaCompraCodigo
                : f.FacturaCompraCodigo == factura.FacturaCompraCodigo))
                throw new InvalidOperationException("El código de compra ya existe.");
            foreach (var detalle in detalles)
            {
                if (detalle.FacturaCompraDetalleID != 0 || detalle.FacturaCompraID.HasValue
                    || detalle.Cantidad is null or <= 0 || detalle.CostoUnitario is null or < 0)
                    throw new ArgumentException("Los detalles deben ser nuevos, con cantidad positiva y costo válido.");
                detalle.Impuesto ??= 0m;
                if (detalle.Impuesto < 0 || decimal.Round(detalle.Impuesto.Value, 2) != detalle.Impuesto
                    || decimal.Round(detalle.CostoUnitario.Value, 2) != detalle.CostoUnitario)
                    throw new ArgumentException("El costo e impuesto deben ser importes con hasta dos decimales y no negativos.");
                var producto = await _context.Producto.AsNoTracking().SingleOrDefaultAsync(p => p.ProductoID == detalle.ProductoID)
                    ?? throw new InvalidOperationException("Uno de los productos no existe.");
                var precio = preciosVenta is not null && preciosVenta.TryGetValue(producto.ProductoID, out var nuevoPrecio)
                    ? nuevoPrecio : producto.PrecioVenta;
                if (precio < detalle.CostoUnitario) throw new ArgumentException(ProductoService.SalePriceBelowCost);
                var hayVentaPosterior = await (from linea in _context.FacturaVentaDetalle
                                               join venta in _context.FacturaVenta on linea.FacturaVentaID equals venta.FacturaVentaID
                                               where linea.ProductoID == detalle.ProductoID && venta.Fecha >= factura.Fecha
                                               select linea.FacturaVentaDetalleID).AnyAsync();
                if (hayVentaPosterior)
                    throw new InvalidOperationException("La fecha de compra alteraría el orden PEPS de ventas ya registradas.");
                detalle.CantidadDisponible = null;
                detalle.Subtotal = decimal.Round(detalle.Cantidad.Value * detalle.CostoUnitario.Value, 2);
            }
            factura.Subtotal = detalles.Sum(d => d.Subtotal ?? 0m);
            factura.Impuesto = detalles.Sum(d => d.Impuesto ?? 0m);
            factura.Total = factura.Subtotal + factura.Impuesto;
            if (factura.Total <= 0) throw new ArgumentException("El total de la compra debe ser mayor que cero.");
            _context.FacturaCompra.Add(factura);
            await _context.SaveChangesAsync();
            foreach (var detalle in detalles)
            {
                detalle.FacturaCompraID = factura.FacturaCompraID;
                _context.FacturaCompraDetalle.Add(detalle);
            }
            await _context.SaveChangesAsync();
            foreach (var detalle in detalles)
                await _inventarioService.RegistrarEntradaAsync(detalle);
            if (preciosVenta is not null)
            {
                foreach (var (productoId, precio) in preciosVenta)
                    await _productoService.CambiarPrecioVentaAsync(productoId, precio);
            }
            if (tipo == TipoPago.Contado)
                await _cajaService.RegistrarMovimientoAsync(new MovimientoCaja
                {
                    FacturaCompraID = factura.FacturaCompraID,
                    TipoMovimiento = TipoMovimientoCaja.Egreso,
                    Concepto = $"Compra {factura.FacturaCompraCodigo}",
                    Monto = factura.Total
                }, requiereCajaAbierta: false);
            await _contabilidadService.RegistrarCompraAsync(factura.FacturaCompraID);
            return factura;
        });
}
