using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Services.Resultados;

public sealed record VentaCreditoSesion(Credito Credito, DateTime Fecha, string Productos)
{
    public decimal TotalPendiente => (Credito.SaldoCapital ?? 0m) + (Credito.SaldoInteres ?? 0m);
    public bool PuedeCobrar => TotalPendiente > 0m;
}
