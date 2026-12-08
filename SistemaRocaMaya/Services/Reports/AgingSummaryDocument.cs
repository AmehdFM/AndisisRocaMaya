using QuestPDF.Fluent;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/// <summary>Antigüedad de saldos resumida en una página.</summary>
public class AgingSummaryDocument(ReportIssuer issuer, DateOnly cutoff, IReadOnlyList<AntiguedadSaldo> rows)
    : SummaryReportDocument(issuer, "Antigüedad de cuentas por cobrar", $"Saldos al {cutoff:dd/MM/yyyy}")
{
    protected override void ComposeSummary(ColumnDescriptor column, ReportAppearance appearance)
    {
        var total = rows.Sum(row => row.Saldo);
        var current = rows.Sum(row => row.Vigente);
        var overdue = total - current;
        var (byBalance, byOverdue) = AgingRanking.Build(rows);
        var late = byOverdue.Where(customer => customer.Days > 0).ToArray();
        var overduePercent = total > 0m ? overdue / total * 100m : 0m;

        Cards(column, appearance,
        [
            new("Total por cobrar", FormatMoney(total), $"{byBalance.Count} cliente(s) con saldo"),
            new("Vencido", FormatMoney(overdue), total > 0m ? $"{overduePercent:N0} % del total" : null),
            new("Clientes en mora", late.Length.ToString(), byBalance.Count > 0 ? $"de {byBalance.Count} con saldo" : null)
        ]);

        var paragraphs = new List<string>();
        if (total <= 0m)
            paragraphs.Add("No hay saldos pendientes por cobrar a la fecha de corte.");
        else
        {
            paragraphs.Add($"Al {cutoff:dd/MM/yyyy}, los clientes deben {FormatMoney(total)}. " +
                (overdue <= 0m ? "Todo está al día." : $"De ese total, {FormatMoney(overdue)} ({overduePercent:N0} %) ya está vencido y {FormatMoney(current)} sigue al día."));
            if (late.Length > 0)
                paragraphs.Add($"El atraso más largo es el de {late[0].Name}: {FormatMoney(late[0].Balance)} con {late[0].Days} día(s) de mora, por lo que es el primero a quien cobrar.");
            paragraphs.Add($"El cliente con mayor saldo es {byBalance[0].Name}, con {FormatMoney(byBalance[0].Balance)} ({byBalance[0].Balance / total * 100m:N0} % del total).");
        }
        Section(column, appearance, "Resumen", paragraphs);

        if (total <= 0m) return;
        var tramos = new[]
        {
            ("al día", current), ("con 1 a 30 días de mora", rows.Sum(row => row.Mora1A30)),
            ("con 31 a 60 días", rows.Sum(row => row.Mora31A60)), ("con 61 a 90 días", rows.Sum(row => row.Mora61A90)),
            ("con más de 90 días", rows.Sum(row => row.MoraMayor90))
        }.Where(item => item.Item2 > 0m).Select(item => $"{FormatMoney(item.Item2)} {item.Item1}");
        Section(column, appearance, "Por antigüedad", [$"El saldo se reparte así: {string.Join("; ", tramos)}."]);
        Charts(column, Chart(appearance, AgingRanking.BalanceChart(byBalance)), Chart(appearance, AgingRanking.OverdueChart(byOverdue)),
            Chart(appearance, AgingRanking.BucketAmounts(rows)), Chart(appearance, AgingRanking.BucketCustomers(byBalance)));
    }
}
