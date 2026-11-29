using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services;

/*
Controla existencias, entradas disponibles y consumos mediante primeras entradas adquiridas.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- InventarioService(AppDbContext context): Inicializa contexto para controlar existencias.
- ObtenerExistenciaAsync(int productoId): Consulta cantidad disponible del producto.
- ObtenerEntradasDisponiblesAsync(int productoId): Lista entradas disponibles por antigüedad.
- ValidarDisponibilidadAsync(int productoId, int cantidad): Verifica existencias suficientes y consistentes.
- RegistrarEntradaAsync(FacturaCompraDetalle detalle): Incorpora compra incrementando existencias disponibles.
- ConsumirPepsAsync(int productoId, int cantidad): Consume entradas antiguas disminuyendo existencias.
- ObtenerValorInventarioAsync(): Valoriza entradas disponibles según costos.
*/
public class InventarioService : IInventarioService
{
    private readonly AppDbContext _context;

    /* Inicializa contexto para controlar existencias. */
    public InventarioService(AppDbContext context)
    {
        _context = context;
    }

    /* Consulta cantidad disponible del producto. */
    public async Task<int> ObtenerExistenciaAsync(int productoId)
    {
        var producto = await _context.Producto.AsNoTracking().SingleOrDefaultAsync(p => p.ProductoID == productoId)
            ?? throw new InvalidOperationException("Producto no encontrado.");
        return producto.Cantidad ?? 0;
    }

    /* Lista entradas disponibles por antigüedad. */
    public async Task<IReadOnlyList<FacturaCompraDetalle>> ObtenerEntradasDisponiblesAsync(int productoId) =>
        await (from detalle in _context.FacturaCompraDetalle.AsNoTracking()
               join factura in _context.FacturaCompra on detalle.FacturaCompraID equals factura.FacturaCompraID
               where detalle.ProductoID == productoId && detalle.CantidadDisponible > 0
               orderby factura.Fecha, factura.FacturaCompraID, detalle.FacturaCompraDetalleID
               select detalle).ToListAsync();

    /* Verifica existencias suficientes y consistentes. */
    public async Task ValidarDisponibilidadAsync(int productoId, int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que cero.");
        var existencia = await ObtenerExistenciaAsync(productoId);
        var entradas = await ObtenerEntradasDisponiblesAsync(productoId);
        var disponible = entradas.Sum(d => d.CantidadDisponible ?? 0);
        if (existencia != disponible)
            throw new InvalidOperationException("La existencia del producto no coincide con sus entradas disponibles.");
        if (cantidad > disponible)
            throw new InvalidOperationException("Existencia insuficiente para completar la operación.");
    }

    /* Incorpora compra incrementando existencias disponibles. */
    public Task RegistrarEntradaAsync(FacturaCompraDetalle detalle) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            var actual = await _context.FacturaCompraDetalle.FindAsync(detalle.FacturaCompraDetalleID)
                ?? throw new InvalidOperationException("Primero registra el detalle de la compra.");
            if (actual.CantidadDisponible is not null)
                throw new InvalidOperationException("Esta entrada ya fue registrada en el inventario.");
            if (actual.Cantidad is null or <= 0 || actual.CostoUnitario is null or < 0)
                throw new ArgumentException("La cantidad y el costo de la entrada no son válidos.");
            var producto = await _context.Producto.FindAsync(actual.ProductoID)
                ?? throw new InvalidOperationException("Producto no encontrado.");
            actual.CantidadDisponible = actual.Cantidad;
            producto.Cantidad = checked((producto.Cantidad ?? 0) + actual.Cantidad.Value);
            producto.Costo = actual.CostoUnitario;
            await _context.SaveChangesAsync();
            return true;
        });

    /* Consume entradas antiguas disminuyendo existencias. */
    public Task<IReadOnlyList<ConsumoPeps>> ConsumirPepsAsync(int productoId, int cantidad) =>
        OperacionDatos.EjecutarAsync<IReadOnlyList<ConsumoPeps>>(_context, async () =>
        {
            await ValidarDisponibilidadAsync(productoId, cantidad);
            var producto = await _context.Producto.FindAsync(productoId)
                ?? throw new InvalidOperationException("Producto no encontrado.");
            var entradas = await (from detalle in _context.FacturaCompraDetalle
                                  join factura in _context.FacturaCompra on detalle.FacturaCompraID equals factura.FacturaCompraID
                                  where detalle.ProductoID == productoId && detalle.CantidadDisponible > 0
                                  orderby factura.Fecha, factura.FacturaCompraID, detalle.FacturaCompraDetalleID
                                  select detalle).ToListAsync();
            var consumos = new List<ConsumoPeps>();
            var pendiente = cantidad;
            foreach (var entrada in entradas)
            {
                if (entrada.CostoUnitario is null or < 0)
                    throw new InvalidOperationException("Una entrada de inventario no tiene un costo válido.");
                var utilizado = Math.Min(pendiente, entrada.CantidadDisponible!.Value);
                entrada.CantidadDisponible -= utilizado;
                consumos.Add(new(entrada.FacturaCompraDetalleID, utilizado, entrada.CostoUnitario.Value));
                pendiente -= utilizado;
                if (pendiente == 0) break;
            }
            producto.Cantidad = checked((producto.Cantidad ?? 0) - cantidad);
            await _context.SaveChangesAsync();
            return consumos;
        });

    /* Valoriza entradas disponibles según costos. */
    public async Task<decimal> ObtenerValorInventarioAsync()
    {
        var entradas = await _context.FacturaCompraDetalle.AsNoTracking()
            .Where(d => d.CantidadDisponible > 0).ToListAsync();
        return entradas.Sum(d => (d.CantidadDisponible ?? 0) * (d.CostoUnitario ?? 0m));
    }
}
