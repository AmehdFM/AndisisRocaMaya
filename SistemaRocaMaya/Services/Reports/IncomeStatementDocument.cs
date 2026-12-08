using QuestPDF.Fluent;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/// <summary>Estado de resultados resumido en una página.</summary>
public class IncomeStatementDocument(ReportIssuer issuer, string period, EstadoResultadosReporte income,
    IReadOnlyList<string> months, IReadOnlyList<EstadoResultadosReporte> history)
    : SummaryReportDocument(issuer, "Estado de resultados", period)
{
    protected override void ComposeSummary(ColumnDescriptor column, ReportAppearance appearance)
    {
        var gross = income.Ingresos - income.Costos;
        var net = income.UtilidadNeta;
        Cards(column, appearance,
        [
            new("Ingresos", FormatMoney(income.Ingresos), "Total vendido en el período"),
            new("Costos y gastos", FormatMoney(income.Costos + income.Gastos),
                $"Mercadería {FormatMoney(income.Costos)} · gastos {FormatMoney(income.Gastos)}"),
            new("Utilidad neta", FormatMoney(net), net > 0m ? "Ganancia" : net < 0m ? "Pérdida" : "Sin ganancia ni pérdida")
        ]);

        var paragraphs = new List<string>();
        if (income.Ingresos == 0m && income.Costos == 0m && income.Gastos == 0m)
            paragraphs.Add("No hay movimientos registrados en el período seleccionado.");
        else
        {
            paragraphs.Add($"En el período {Period}, el negocio vendió {FormatMoney(income.Ingresos)}. De ese dinero, {FormatMoney(income.Costos)} " +
                $"se fueron en el costo de la mercadería vendida y {FormatMoney(income.Gastos)} en gastos, por lo que " +
                (net > 0m ? $"la ganancia fue de {FormatMoney(net)}." : net < 0m ? $"hubo una pérdida de {FormatMoney(-net)}." : "no hubo ganancia ni pérdida."));
            if (income.Ingresos > 0m)
                paragraphs.Add($"Por cada L 100 vendidos, L {income.Costos / income.Ingresos * 100m:N2} corresponden al costo de la mercadería, " +
                    $"L {income.Gastos / income.Ingresos * 100m:N2} a gastos y " +
                    (net >= 0m ? $"quedan L {net / income.Ingresos * 100m:N2} de utilidad." : $"se pierden L {-net / income.Ingresos * 100m:N2}."));
            var top = income.Cuentas.Where(account => account.TipoCuenta == TipoCuenta.Gasto)
                .Select(account => (account.Nombre, Amount: account.Debe - account.Haber)).Where(item => item.Amount > 0m)
                .OrderByDescending(item => item.Amount).FirstOrDefault();
            if (top.Nombre is not null && income.Gastos > 0m)
                paragraphs.Add($"El gasto más grande es {top.Nombre}, con {FormatMoney(top.Amount)} ({top.Amount / income.Gastos * 100m:N0} % de los gastos).");
        }
        Section(column, appearance, "Resumen del período", paragraphs);

        var reading = new List<string>
        {
            $"La utilidad bruta ({FormatMoney(gross)}) es lo que deja la venta después de pagar la mercadería; de ahí se pagan los gastos y lo que sobra es la utilidad neta."
        };
        if (gross < 0m) reading.Add("Como el costo de la mercadería supera las ventas, conviene revisar los precios de venta.");
        else if (net < 0m && income.Gastos > gross) reading.Add("Los gastos son mayores que la utilidad bruta, por eso el resultado es negativo.");
        Section(column, appearance, "Cómo leerlo", reading);

        Charts(column, Chart(appearance, FinancialCharts.Income(months, history)),
            Chart(appearance, FinancialCharts.IncomeShare(income)), Chart(appearance, FinancialCharts.TopExpenses(income)),
            Line(appearance, "Margen neto por mes", FinancialCharts.IncomeMargin(months, history)));
    }
}
