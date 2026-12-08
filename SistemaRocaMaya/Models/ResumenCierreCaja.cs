namespace SistemaRocaMaya.Models;

public sealed record ResumenCierreCaja(int SesionCajaID, decimal MontoInicial, decimal VentasEfectivo,
    decimal AbonosEfectivo, decimal OtrosIngresosEfectivo, decimal Egresos)
{
    public decimal MontoEsperado => MontoInicial + VentasEfectivo + AbonosEfectivo + OtrosIngresosEfectivo - Egresos;

    internal static ResumenCierreCaja Crear(SesionCaja sesion, IReadOnlyList<MovimientoCaja> movimientos)
    {
        var ingresos = movimientos.Where(m => m.TipoMovimiento == TipoMovimientoCaja.Ingreso);
        return new(sesion.SesionCajaID, sesion.MontoInicial ?? 0m,
            ingresos.Where(m => m.FacturaVentaID.HasValue).Sum(m => m.Monto ?? 0m),
            ingresos.Where(m => m.AbonoCreditoID.HasValue).Sum(m => m.Monto ?? 0m),
            ingresos.Where(m => !m.FacturaVentaID.HasValue && !m.AbonoCreditoID.HasValue).Sum(m => m.Monto ?? 0m),
            movimientos.Where(m => m.TipoMovimiento == TipoMovimientoCaja.Egreso).Sum(m => m.Monto ?? 0m));
    }
}
