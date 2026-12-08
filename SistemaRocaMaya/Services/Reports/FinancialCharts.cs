using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/// <summary>Gráficos de los estados financieros. Los que están en pantalla se construyen aquí para que el informe sea idéntico.</summary>
public static class FinancialCharts
{
    // En pantalla: Contabilidad > Situación financiera.
    public static ReportChart Position(SituacionFinancieraReporte position) => new("Activos, pasivos y patrimonio",
        ["Activos", "Pasivos", "Patrimonio"], [new("Saldo", [position.Activos, position.Pasivos, position.Patrimonio])]);

    // En pantalla: Contabilidad > Estado de resultados.
    public static ReportChart Income(IReadOnlyList<string> months, IReadOnlyList<EstadoResultadosReporte> reports) =>
        new("Ingresos, gastos y utilidad neta por mes", months,
            [new("Ingresos", reports.Select(report => report.Ingresos).ToArray()),
                new("Gastos", reports.Select(report => report.Gastos).ToArray()),
                new("Utilidad neta", reports.Select(report => report.UtilidadNeta).ToArray())]);

    // Solo en el informe.
    public static ReportLine IncomeMargin(IReadOnlyList<string> months, IReadOnlyList<EstadoResultadosReporte> reports) =>
        new(months, reports.Select(report => report.Ingresos > 0m ? (decimal?)Math.Round(report.UtilidadNeta / report.Ingresos * 100m, 2) : null).ToArray(), "% de las ventas");

    public static ReportChart? IncomeShare(EstadoResultadosReporte income)
    {
        if (income.Ingresos <= 0m) return null;
        var values = new[] { income.Costos, income.Gastos, income.UtilidadNeta }.Select(value => Math.Round(value / income.Ingresos * 100m, 2)).ToArray();
        return new("Dónde se va cada L 100 vendidos", ["Mercadería", "Gastos", "Utilidad neta"], [new("Porcentaje de las ventas", values)])
        {
            Unit = "% de las ventas",
            ValueLabels = values.Select(value => $"{value:N1} %").ToArray()
        };
    }

    public static ReportChart? TopExpenses(EstadoResultadosReporte income)
    {
        var top = income.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Gasto)
            .Select(account => (account.Nombre, Amount: account.Debe - account.Haber)).Where(item => item.Amount > 0m)
            .OrderByDescending(item => item.Amount).Take(5).ToArray();
        return top.Length == 0 ? null : Horizontal("Gastos por cuenta", top);
    }

    public static ReportChart? AssetBreakdown(SituacionFinancieraReporte position)
    {
        var top = position.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Activo)
            .Select(account => (account.Nombre, Amount: account.Debe - account.Haber)).Where(item => item.Amount > 0m)
            .OrderByDescending(item => item.Amount).Take(6).ToArray();
        return top.Length == 0 ? null : Horizontal("En qué están los activos", top);
    }

    public static ReportChart? Financing(SituacionFinancieraReporte position)
    {
        if (position.Activos <= 0m) return null;
        var values = new[] { position.Pasivos, position.Patrimonio }.Select(value => Math.Round(value / position.Activos * 100m, 2)).ToArray();
        return new("Quién financia el negocio", ["Deuda (pasivos)", "Propietario (patrimonio)"], [new("Porcentaje de los activos", values)])
        {
            Unit = "% de los activos",
            ValueLabels = values.Select(value => $"{value:N1} %").ToArray()
        };
    }

    public static ReportChart? LiabilityEquityBreakdown(SituacionFinancieraReporte position)
    {
        var items = position.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Pasivo)
            .Select(account => (account.Nombre, Amount: account.Haber - account.Debe))
            .Concat(position.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Patrimonio)
                .Select(account => (account.Nombre, Amount: account.Haber - account.Debe)))
            .Append((Nombre: "Resultado acumulado", Amount: position.ResultadoAcumulado))
            .Where(item => item.Amount != 0m).OrderByDescending(item => item.Amount).Take(6).ToArray();
        return items.Length == 0 ? null : Horizontal("Deudas y patrimonio", items);
    }

    private static ReportChart Horizontal(string title, IReadOnlyList<(string Nombre, decimal Amount)> items) =>
        new(title, items.Select(item => item.Nombre).ToArray(), [new("Saldo", items.Select(item => item.Amount).ToArray())])
        {
            Horizontal = true,
            ValueLabels = items.Select(item => $"L {item.Amount:N2}").ToArray()
        };
}
