using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

public sealed record AgingBar(int CustomerId, string Name, string Value, double Fraction, string Level)
{
    public double Height => Math.Max(0, Fraction) * 110;
}

internal sealed record AgingPresentation(IReadOnlyList<AgingBar> Balance, IReadOnlyList<AgingBar> Overdue,
    IReadOnlyList<AntiguedadSaldo> Details)
{
    private const int CustomerLimit = 5;

    internal static AgingPresentation Build(IReadOnlyList<AntiguedadSaldo> rows)
    {
        var customers = rows.GroupBy(row => row.ClienteID).Select(group => new CustomerBalance(
            group.Key, group.First().ClienteNombre, group.Sum(row => row.Saldo),
            group.Max(row => row.DiasMora), group.ToArray())).ToArray();

        var byBalance = customers.OrderByDescending(customer => customer.Balance)
            .ThenByDescending(customer => customer.Days).ThenBy(customer => customer.Name).ThenBy(customer => customer.Id).ToArray();
        var byOverdue = customers.OrderByDescending(customer => customer.Days)
            .ThenByDescending(customer => customer.Balance).ThenBy(customer => customer.Name).ThenBy(customer => customer.Id).ToArray();

        var maxBalance = Math.Max(1m, byBalance.FirstOrDefault()?.Balance ?? 0m);
        var maxDays = Math.Max(1, byOverdue.FirstOrDefault()?.Days ?? 0);
        return new(
            byBalance.Take(CustomerLimit).Select(customer => new AgingBar(customer.Id, customer.Name,
                $"L {customer.Balance:N2}", (double)(customer.Balance / maxBalance),
                customer.Balance <= 500m ? "Bajo" : customer.Balance <= 1000m ? "Medio" : "Alto")).ToArray(),
            byOverdue.Take(CustomerLimit).Select(customer => new AgingBar(customer.Id, customer.Name,
                $"{customer.Days} días", (double)customer.Days / maxDays,
                customer.Days <= 15 ? "Bajo" : customer.Days <= 30 ? "Medio" : "Alto")).ToArray(),
            byOverdue.SelectMany(customer => customer.Rows).ToArray());
    }

    private sealed record CustomerBalance(int Id, string Name, decimal Balance, int Days, IReadOnlyList<AntiguedadSaldo> Rows);
}
