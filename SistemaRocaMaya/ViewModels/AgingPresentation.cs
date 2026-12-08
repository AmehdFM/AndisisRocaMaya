using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

public sealed record AgingBar(int CustomerId, string Name, string Value, double Fraction, string Level)
{
    public double Height => Math.Max(0, Fraction) * 110;
}

internal sealed record AgingPresentation(IReadOnlyList<AgingBar> Balance, IReadOnlyList<AgingBar> Overdue,
    IReadOnlyList<AntiguedadSaldo> Details, ReportChart BalanceChart, ReportChart OverdueChart)
{
    internal static AgingPresentation Build(IReadOnlyList<AntiguedadSaldo> rows)
    {
        var (byBalance, byOverdue) = AgingRanking.Build(rows);
        var maxBalance = Math.Max(1m, byBalance.FirstOrDefault()?.Balance ?? 0m);
        var maxDays = Math.Max(1, byOverdue.FirstOrDefault()?.Days ?? 0);
        return new(
            byBalance.Take(AgingRanking.Limit).Select(customer => new AgingBar(customer.CustomerId, customer.Name,
                $"L {customer.Balance:N2}", (double)(customer.Balance / maxBalance), AgingRanking.BalanceLevel(customer.Balance))).ToArray(),
            byOverdue.Take(AgingRanking.Limit).Select(customer => new AgingBar(customer.CustomerId, customer.Name,
                $"{customer.Days} días", (double)customer.Days / maxDays, AgingRanking.DaysLevel(customer.Days))).ToArray(),
            byOverdue.SelectMany(customer => rows.Where(row => row.ClienteID == customer.CustomerId)).ToArray(),
            AgingRanking.BalanceChart(byBalance), AgingRanking.OverdueChart(byOverdue));
    }
}
