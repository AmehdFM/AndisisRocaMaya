using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Resultados;

public sealed record FacturaCreditoCliente(Credito Credito, FacturaVenta? Factura,
    IReadOnlyList<ProductoCreditoCliente> Productos, IReadOnlyList<AbonoCredito> Abonos)
{
    public ReferenciaDocumento Referencia => Credito.FacturaVentaID is int id
        ? ReferenciaDocumento.CrearVenta(id, Factura?.FacturaVentaCodigo, Factura?.FolioExterno)
        : ReferenciaDocumento.Crear("Crédito", Credito.CreditoID, Credito.CreditoCodigo, "CRE-");
    public DateTime? Fecha => Factura?.Fecha ?? Credito.FechaInicio?.ToDateTime(TimeOnly.MinValue);
    public decimal Saldo => (Credito.SaldoCapital ?? 0m) + (Credito.SaldoInteres ?? 0m);
    public decimal TotalAbonado => Abonos.Sum(abono => abono.MontoTotal ?? 0m);
    public bool PuedeAbonar => Saldo > 0m;
}

public sealed record ProductoCreditoCliente(string Nombre, int? Cantidad, decimal? Precio, decimal Total);
