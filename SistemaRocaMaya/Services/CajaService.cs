using Microsoft.EntityFrameworkCore;
using SistemaRocaMaya.Data;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.Services;

/*
Gestiona apertura, movimientos y cierre conciliado del efectivo en caja.
Atributos:
- _context: Contexto persistente para operaciones empresariales.
Métodos:
- CajaService(AppDbContext context): Inicializa contexto para gestionar caja.
- ObtenerSesionAbiertaAsync(): Consulta sesión actualmente abierta existente.
- ObtenerSesionesAsync(DateOnly desde, DateOnly hasta): Lista sesiones dentro del período.
- AbrirAsync: Abre caja validando fondo inicial y el saldo cuando corresponde.
- RegistrarMovimientoAsync: Registra movimientos y permite operaciones administrativas sin sesión abierta.
- ObtenerMovimientosAsync(int sesionCajaId, bool soloAbierta = false): Lista movimientos ordenados por sesión.
- CalcularMontoEsperadoAsync(int sesionCajaId): Calcula efectivo inicial más movimientos.
- CerrarAsync(int sesionCajaId, decimal montoRealContado): Cierra caja conciliando efectivo contado.
- ValidarOrigenAsync(MovimientoCaja movimiento): Verifica documentos asociados al movimiento.
*/
public class CajaService : ICajaService
{
    private readonly AppDbContext _context;
    private readonly IContabilidadService _contabilidad;

    /* Inicializa contexto para gestionar caja. */
    public CajaService(AppDbContext context, IContabilidadService? contabilidad = null)
    {
        _context = context;
        _contabilidad = contabilidad ?? new ContabilidadService(context);
    }

    /* Consulta sesión actualmente abierta existente. */
    public Task<SesionCaja?> ObtenerSesionAbiertaAsync() =>
        _context.SesionCaja.AsNoTracking().SingleOrDefaultAsync(s => s.Estado == EstadoSesionCaja.Abierta);

    /* Lista sesiones dentro del período. */
    public async Task<IReadOnlyList<SesionCaja>> ObtenerSesionesAsync(DateOnly desde, DateOnly hasta)
    {
        if (desde > hasta) throw new ArgumentException("El período de consulta no es válido.");
        return await _context.SesionCaja.AsNoTracking().Where(s => s.Fecha >= desde && s.Fecha <= hasta)
            .OrderByDescending(s => s.SesionCajaID).ToListAsync();
    }

    public Task<decimal> ObtenerSaldoDisponibleAperturaAsync() => ObtenerSaldoDisponibleAperturaAsync(DateTime.Now);

    private async Task<decimal> ObtenerSaldoDisponibleAperturaAsync(DateTime hasta) =>
        Math.Max(0m, await _contabilidad.ObtenerSaldoCajaAsync(hasta));

    /* Abre caja validando fondo inicial. */
    public Task<SesionCaja> AbrirAsync(decimal montoInicial, bool limitarAlSaldoContable = false) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (montoInicial < 0 || decimal.Round(montoInicial, 2) != montoInicial)
                throw new ArgumentException("El fondo inicial debe ser positivo o cero y tener hasta dos decimales.");
            if (await _context.SesionCaja.AnyAsync(s => s.Estado == EstadoSesionCaja.Abierta))
                throw new InvalidOperationException("Ya hay una caja abierta.");
            var ahora = DateTime.Now;
            if (limitarAlSaldoContable)
            {
                var disponible = await ObtenerSaldoDisponibleAperturaAsync(ahora);
                if (montoInicial > disponible) throw new MontoAperturaExcedidoException(disponible);
            }
            var fecha = DateOnly.FromDateTime(ahora);
            var sesion = new SesionCaja
            {
                SesionCajaCodigo = await GeneradorCodigoRegistro.GenerarAsync(
                    _context.SesionCaja.Select(e => e.SesionCajaCodigo), CodigoRegistro.SesionCaja, fecha),
                Fecha = fecha,
                HoraApertura = TimeOnly.FromDateTime(ahora),
                MontoInicial = montoInicial,
                TotalVentasContado = 0m,
                TotalOtrosIngresos = 0m,
                TotalEgresos = 0m,
                MontoEsperado = montoInicial,
                Estado = EstadoSesionCaja.Abierta
            };
            _context.SesionCaja.Add(sesion);
            await _context.SaveChangesAsync();
            return sesion;
        });

    /* Registra el movimiento y actualiza el efectivo si existe una sesión abierta. */
    public Task<MovimientoCaja> RegistrarMovimientoAsync(MovimientoCaja movimiento, bool requiereCajaAbierta = true) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (movimiento.MovimientoCajaID != 0 || movimiento.Monto is null or <= 0
                || decimal.Round(movimiento.Monto.Value, 2) != movimiento.Monto)
                throw new ArgumentException("El movimiento debe ser nuevo y tener un monto positivo con hasta dos decimales.");
            if (movimiento.TipoMovimiento is not TipoMovimientoCaja tipo || !Enum.IsDefined(tipo)
                || string.IsNullOrWhiteSpace(movimiento.Concepto))
                throw new ArgumentException("Indica el tipo y concepto del movimiento.");
            var referencias = (movimiento.FacturaVentaID.HasValue ? 1 : 0)
                + (movimiento.FacturaCompraID.HasValue ? 1 : 0) + (movimiento.AbonoCreditoID.HasValue ? 1 : 0);
            if (referencias > 1) throw new ArgumentException("El movimiento solo puede tener un documento de origen.");
            var sesion = await _context.SesionCaja.SingleOrDefaultAsync(s => s.Estado == EstadoSesionCaja.Abierta);
            if (sesion is null && requiereCajaAbierta)
                throw new InvalidOperationException("Abre la caja antes de registrar movimientos.");
            if (movimiento.SesionCajaID.HasValue && movimiento.SesionCajaID != sesion?.SesionCajaID)
                throw new InvalidOperationException("El movimiento no pertenece a la caja abierta.");
            movimiento.Fecha ??= DateTime.Now;
            if (movimiento.Fecha > DateTime.Now)
                throw new ArgumentException("La fecha del movimiento no puede ser futura.");
            if (sesion is not null && movimiento.Fecha < sesion.Fecha!.Value.ToDateTime(sesion.HoraApertura!.Value))
                throw new ArgumentException("La fecha debe estar dentro de la sesión abierta.");
            await ValidarOrigenAsync(movimiento);
            movimiento.SesionCajaID = sesion?.SesionCajaID;
            movimiento.Concepto = movimiento.Concepto.Trim();
            _context.MovimientoCaja.Add(movimiento);
            if (sesion is not null)
            {
                if (tipo == TipoMovimientoCaja.Egreso)
                    sesion.TotalEgresos = (sesion.TotalEgresos ?? 0m) + movimiento.Monto.Value;
                else if (movimiento.FacturaVentaID.HasValue)
                    sesion.TotalVentasContado = (sesion.TotalVentasContado ?? 0m) + movimiento.Monto.Value;
                else
                    sesion.TotalOtrosIngresos = (sesion.TotalOtrosIngresos ?? 0m) + movimiento.Monto.Value;
                sesion.MontoEsperado = (sesion.MontoInicial ?? 0m) + (sesion.TotalVentasContado ?? 0m)
                    + (sesion.TotalOtrosIngresos ?? 0m) - (sesion.TotalEgresos ?? 0m);
                if (sesion.MontoEsperado < 0)
                    throw new InvalidOperationException("El egreso supera el efectivo disponible en caja.");
            }
            await _context.SaveChangesAsync();
            return movimiento;
        });

    /* Lista movimientos ordenados por sesión. */
    public async Task<IReadOnlyList<MovimientoCaja>> ObtenerMovimientosAsync(int sesionCajaId, bool soloAbierta = false) =>
        await _context.MovimientoCaja.AsNoTracking().Where(m => m.SesionCajaID == sesionCajaId &&
                (!soloAbierta || _context.SesionCaja.Any(s => s.SesionCajaID == sesionCajaId && s.Estado == EstadoSesionCaja.Abierta)))
            .OrderBy(m => m.Fecha).ThenBy(m => m.MovimientoCajaID).ToListAsync();

    /* Calcula efectivo inicial más movimientos. */
    public async Task<decimal> CalcularMontoEsperadoAsync(int sesionCajaId)
    {
        var sesion = await _context.SesionCaja.AsNoTracking().SingleOrDefaultAsync(s => s.SesionCajaID == sesionCajaId)
            ?? throw new InvalidOperationException("Sesión de caja no encontrada.");
        return ResumenCierreCaja.Crear(sesion, await ObtenerMovimientosAsync(sesionCajaId)).MontoEsperado;
    }

    public async Task<ResumenCierreCaja> ObtenerResumenCierreAsync(int sesionCajaId)
    {
        var sesion = await _context.SesionCaja.AsNoTracking().SingleOrDefaultAsync(s =>
            s.SesionCajaID == sesionCajaId && s.Estado == EstadoSesionCaja.Abierta)
            ?? throw new InvalidOperationException("La sesión de caja ya no está abierta.");
        return ResumenCierreCaja.Crear(sesion, await ObtenerMovimientosAsync(sesionCajaId));
    }

    /* Persiste el cierre y su ajuste contable en la misma transacción. */
    public Task<SesionCaja> CerrarAsync(int sesionCajaId, decimal montoRealContado, ResumenCierreCaja? resumenConfirmado = null) =>
        OperacionDatos.EjecutarAsync(_context, async () =>
        {
            if (montoRealContado < 0 || decimal.Round(montoRealContado, 2) != montoRealContado)
                throw new ArgumentException("El monto contado debe ser positivo o cero y tener hasta dos decimales.");
            var sesion = await _context.SesionCaja.FindAsync(sesionCajaId)
                ?? throw new InvalidOperationException("Sesión de caja no encontrada.");
            await _context.Entry(sesion).ReloadAsync();
            if (sesion.Estado != EstadoSesionCaja.Abierta)
                throw new InvalidOperationException("La caja ya está cerrada.");

            var resumen = ResumenCierreCaja.Crear(sesion, await ObtenerMovimientosAsync(sesionCajaId));
            if (resumenConfirmado is not null && resumen != resumenConfirmado)
                throw new InvalidOperationException("Los movimientos del turno cambiaron. Revisa el resumen actualizado antes de confirmar.");

            var ahora = DateTime.Now;
            var diferencia = montoRealContado - resumen.MontoEsperado;
            sesion.TotalVentasContado = resumen.VentasEfectivo;
            sesion.TotalOtrosIngresos = resumen.AbonosEfectivo + resumen.OtrosIngresosEfectivo;
            sesion.TotalEgresos = resumen.Egresos;
            sesion.MontoEsperado = resumen.MontoEsperado;
            sesion.MontoRealContado = montoRealContado;
            sesion.Diferencia = diferencia;
            sesion.HoraCierre = TimeOnly.FromDateTime(ahora);
            sesion.Estado = diferencia switch
            {
                < 0m => EstadoSesionCaja.CerradaConFaltante,
                > 0m => EstadoSesionCaja.CerradaConSobrante,
                _ => EstadoSesionCaja.Cerrada
            };
            await _context.SaveChangesAsync();
            if (diferencia != 0m)
                await _contabilidad.RegistrarAjusteCierreAsync(sesionCajaId, ahora);
            return sesion;
        });

    /* Verifica documentos asociados al movimiento. */
    private async Task ValidarOrigenAsync(MovimientoCaja movimiento)
    {
        if (movimiento.FacturaVentaID is int ventaId)
        {
            var venta = await _context.FacturaVenta.FindAsync(ventaId)
                ?? throw new InvalidOperationException("Venta no encontrada.");
            if (venta.TipoPago != TipoPago.Contado || movimiento.TipoMovimiento != TipoMovimientoCaja.Ingreso || movimiento.Monto != venta.Total)
                throw new ArgumentException("El movimiento debe corresponder al total de una venta al contado.");
            if (await _context.MovimientoCaja.AnyAsync(m => m.FacturaVentaID == ventaId))
                throw new InvalidOperationException("La venta ya tiene un movimiento de caja.");
        }
        if (movimiento.FacturaCompraID is int compraId)
        {
            var compra = await _context.FacturaCompra.FindAsync(compraId)
                ?? throw new InvalidOperationException("Compra no encontrada.");
            if (compra.TipoPago != TipoPago.Contado || movimiento.TipoMovimiento != TipoMovimientoCaja.Egreso || movimiento.Monto != compra.Total)
                throw new ArgumentException("El movimiento debe corresponder al total de una compra al contado.");
            if (await _context.MovimientoCaja.AnyAsync(m => m.FacturaCompraID == compraId))
                throw new InvalidOperationException("La compra ya tiene un movimiento de caja.");
        }
        if (movimiento.AbonoCreditoID is int abonoId)
        {
            var abono = await _context.AbonoCredito.FindAsync(abonoId)
                ?? throw new InvalidOperationException("Abono no encontrado.");
            if (movimiento.TipoMovimiento != TipoMovimientoCaja.Ingreso || movimiento.Monto != abono.MontoTotal)
                throw new ArgumentException("El movimiento debe corresponder al total del abono.");
            if (await _context.MovimientoCaja.AnyAsync(m => m.AbonoCreditoID == abonoId))
                throw new InvalidOperationException("El abono ya tiene un movimiento de caja.");
        }
    }
}
