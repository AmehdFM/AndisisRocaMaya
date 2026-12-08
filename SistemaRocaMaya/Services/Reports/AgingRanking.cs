using SistemaRocaMaya.Assets;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

public sealed record AgingRankEntry(int CustomerId, string Name, decimal Balance, int Days);

/*
Ordena a los clientes por saldo y por atraso y arma los dos gráficos de antigüedad de saldos.
La pantalla de Crédito y el informe usan estas mismas reglas y colores.
Atributos:
- Limit: Cantidad de clientes que se grafican.
Métodos:
- Build(rows): Agrupa por cliente y ordena por saldo y por atraso.
- BalanceLevel(balance): Nivel Bajo, Medio o Alto según el saldo.
- DaysLevel(days): Nivel Bajo, Medio o Alto según los días de mora.
- BalanceChart(entries) y OverdueChart(entries): Gráficos coloreados por nivel.
*/
public static class AgingRanking
{
    public const int Limit = 5;
    public const string BalanceRule = "Verde hasta L 500, ámbar hasta L 1,000 y rojo para montos mayores";
    public const string OverdueRule = "Verde hasta 15 días, ámbar hasta 30 días y rojo para atrasos mayores";

    public static (IReadOnlyList<AgingRankEntry> ByBalance, IReadOnlyList<AgingRankEntry> ByOverdue) Build(IReadOnlyList<AntiguedadSaldo> rows)
    {
        var customers = rows.GroupBy(row => row.ClienteID).Select(group => new AgingRankEntry(
            group.Key, group.First().ClienteNombre, group.Sum(row => row.Saldo), group.Max(row => row.DiasMora))).ToArray();
        return (customers.OrderByDescending(customer => customer.Balance).ThenByDescending(customer => customer.Days)
                .ThenBy(customer => customer.Name).ThenBy(customer => customer.CustomerId).ToArray(),
            customers.OrderByDescending(customer => customer.Days).ThenByDescending(customer => customer.Balance)
                .ThenBy(customer => customer.Name).ThenBy(customer => customer.CustomerId).ToArray());
    }

    public static string BalanceLevel(decimal balance) => balance <= 500m ? "Bajo" : balance <= 1000m ? "Medio" : "Alto";

    public static string DaysLevel(int days) => days <= 15 ? "Bajo" : days <= 30 ? "Medio" : "Alto";

    public static ReportChart BalanceChart(IReadOnlyList<AgingRankEntry> byBalance)
    {
        var shown = byBalance.Take(Limit).ToArray();
        return new("Saldo pendiente por cliente", shown.Select(customer => customer.Name).ToArray(),
            [new("Saldo pendiente", shown.Select(customer => customer.Balance).ToArray())])
        {
            ValueLabels = shown.Select(customer => $"L {customer.Balance:N2}").ToArray()
        };
    }

    public static ReportChart OverdueChart(IReadOnlyList<AgingRankEntry> byOverdue)
    {
        var shown = byOverdue.Take(Limit).ToArray();
        return new("Mayor antigüedad por cliente", shown.Select(customer => customer.Name).ToArray(),
            [new("Días de mora", shown.Select(customer => (decimal)customer.Days).ToArray())])
        {
            Unit = "Días",
            ValueLabels = shown.Select(customer => $"{customer.Days} días").ToArray()
        };
    }

    public static ReportChart BucketAmounts(IReadOnlyList<AntiguedadSaldo> rows) => new("Saldo por tramo de antigüedad",
        Buckets, [new("Saldo", [rows.Sum(row => row.Vigente), rows.Sum(row => row.Mora1A30), rows.Sum(row => row.Mora31A60),
            rows.Sum(row => row.Mora61A90), rows.Sum(row => row.MoraMayor90)])]);

    public static ReportChart BucketCustomers(IReadOnlyList<AgingRankEntry> customers)
    {
        var counts = new decimal[]
        {
            customers.Count(customer => customer.Days == 0), customers.Count(customer => customer.Days is >= 1 and <= 30),
            customers.Count(customer => customer.Days is >= 31 and <= 60), customers.Count(customer => customer.Days is >= 61 and <= 90),
            customers.Count(customer => customer.Days > 90)
        };
        return new("Clientes por tramo de mora", Buckets, [new("Clientes", counts)])
        {
            Unit = "Clientes",
            ValueLabels = counts.Select(count => count.ToString("0")).ToArray()
        };
    }

    private static readonly string[] Buckets = ["Al día", "1–30 días", "31–60 días", "61–90 días", "Más de 90"];

    private static string Color(string level) => level switch
    {
        "Medio" => RocaMayaTokens.Color.Chart.Palette.Vanilla.Base,
        "Alto" => RocaMayaTokens.Color.Chart.Palette.Rose.Base,
        _ => RocaMayaTokens.Color.Chart.Palette.Mint.Base
    };
}
