using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

public sealed record AccountingReportLine(string Concept, decimal? Amount, int Level = 0);

public sealed record AccountingJournalEntry(DateTime Date, ReferenciaDocumento Reference,
    string Concept, IReadOnlyList<FilaDiario> Lines);

internal static class AccountingReportPresentation
{
    public static IReadOnlyList<AccountingReportLine> Income(EstadoResultadosReporte report)
    {
        var rows = new List<AccountingReportLine>();
        var sales = report.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Ingreso && !OtherIncome(account)).ToArray();
        var costs = report.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Costo).ToArray();
        var operating = report.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Gasto &&
            !FinancialCost(account) && !IncomeTax(account) && !OtherExpense(account)).ToArray();
        var other = report.Cuentas.Where(account => OtherIncome(account) ||
            (OtherExpense(account) && !IncomeTax(account))).ToArray();
        var financial = report.Cuentas.Where(account => FinancialCost(account) && !IncomeTax(account)).ToArray();
        var tax = report.Cuentas.Where(IncomeTax).ToArray();

        var netSales = Section("Ingresos Netos", sales);
        var netCost = Section("Costo Neto", costs);
        var gross = netSales - netCost;
        rows.Add(new("Utilidad Bruta", gross));
        var operatingProfit = gross - Section("Gastos operativos", operating);
        rows.Add(new("Utilidad Operativa", operatingProfit));
        var otherBalance = Section("Otros Ingresos y Gastos", other, net: true);
        var financeCost = Section("Costos financieros", financial);
        rows.Add(new("Utilidad Antes de Impuestos", operatingProfit + otherBalance - financeCost));
        Section("Impuesto sobre la renta", tax);
        rows.Add(new("Utilidad Neta", report.UtilidadNeta));
        return rows;

        decimal Section(string title, IReadOnlyList<SaldoCuentaReporte> accounts, bool net = false)
        {
            decimal Amount(SaldoCuentaReporte account) => account.TipoCuenta == TipoCuenta.Ingreso
                ? account.Haber - account.Debe : (net ? -1 : 1) * (account.Debe - account.Haber);
            var total = accounts.Sum(Amount);
            rows.Add(new(title, total));
            rows.AddRange(accounts.Select(account => new AccountingReportLine(account.Nombre, Amount(account), 2)));
            return total;
        }
    }

    public static (IReadOnlyList<AccountingReportLine> Assets, IReadOnlyList<AccountingReportLine> LiabilitiesAndEquity,
        decimal CurrentAssets, decimal CurrentLiabilities) Position(SituacionFinancieraReporte report)
    {
        var assets = new List<AccountingReportLine> { new("Activo", report.Activos) };
        var liabilities = new List<AccountingReportLine> { new("Pasivo", report.Pasivos) };
        var currentAssets = AddBreakdown(assets, TipoCuenta.Activo, "Activo", "11", "12");
        var currentLiabilities = AddBreakdown(liabilities, TipoCuenta.Pasivo, "Pasivo", "21", "22");
        liabilities.Add(new("Patrimonio", report.Patrimonio));
        liabilities.Add(new("Patrimonio del propietario", null, 1));
        liabilities.AddRange(report.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Patrimonio)
            .Select(account => new AccountingReportLine(account.Nombre, account.Haber - account.Debe, 2)));
        liabilities.Add(new("Resultado acumulado", report.ResultadoAcumulado, 2));
        liabilities.Add(new("Total pasivo y patrimonio", report.Pasivos + report.Patrimonio));
        return (assets, liabilities, currentAssets, currentLiabilities);

        decimal AddBreakdown(List<AccountingReportLine> destination, TipoCuenta type, string title, string current, string nonCurrent)
        {
            var accounts = report.Cuentas.Where(account => account.TipoCuenta == type).ToArray();
            decimal Amount(SaldoCuentaReporte account) => type == TipoCuenta.Activo
                ? account.Debe - account.Haber : account.Haber - account.Debe;
            var currentBalance = AddGroup($"{title} corriente", accounts.Where(account => account.Codigo.StartsWith(current, StringComparison.Ordinal)));
            AddGroup($"{title} no corriente", accounts.Where(account => account.Codigo.StartsWith(nonCurrent, StringComparison.Ordinal)));
            var unclassified = accounts.Where(account => !account.Codigo.StartsWith(current, StringComparison.Ordinal) &&
                !account.Codigo.StartsWith(nonCurrent, StringComparison.Ordinal)).ToArray();
            if (unclassified.Length > 0) AddGroup("Otras cuentas", unclassified);
            return currentBalance;

            decimal AddGroup(string group, IEnumerable<SaldoCuentaReporte> entries)
            {
                var lines = entries.Select(account => new AccountingReportLine(account.Nombre, Amount(account), 2)).ToArray();
                var total = lines.Sum(line => line.Amount ?? 0m);
                destination.Add(new(group, total, 1));
                destination.AddRange(lines);
                return total;
            }
        }
    }

    private static bool OtherIncome(SaldoCuentaReporte account) =>
        account.TipoCuenta == TipoCuenta.Ingreso && account.Codigo is "4102" or "4104";

    private static bool OtherExpense(SaldoCuentaReporte account) =>
        account.TipoCuenta == TipoCuenta.Gasto && account.Nombre.StartsWith("Otros gastos", StringComparison.OrdinalIgnoreCase) &&
        !account.Codigo.StartsWith("61", StringComparison.Ordinal) && !FinancialCost(account);

    private static bool FinancialCost(SaldoCuentaReporte account) =>
        account.TipoCuenta == TipoCuenta.Gasto && account.Codigo.StartsWith("62", StringComparison.Ordinal);

    private static bool IncomeTax(SaldoCuentaReporte account) =>
        account.TipoCuenta == TipoCuenta.Gasto &&
        (account.Nombre.Contains("impuesto sobre la renta", StringComparison.OrdinalIgnoreCase) ||
         account.Nombre.Equals("ISR", StringComparison.OrdinalIgnoreCase) ||
         account.Nombre.StartsWith("ISR ", StringComparison.OrdinalIgnoreCase));
}
