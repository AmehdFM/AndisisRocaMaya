using SistemaRocaMaya.Services.Reports;

namespace SistemaRocaMaya.ViewModels;

public sealed record AccountingIndicatorViewModel(string Nombre, decimal? Valor, string Unidad,
    IReadOnlyList<IndicatorMonth> Months)
{
    public decimal? Threshold => Nombre switch
    {
        "Liquidez corriente" => 1.5m,
        "Prueba ácida" => 1m,
        "Endeudamiento total" => 60m,
        _ => null
    };

    public string Ideal => Nombre switch
    {
        "Liquidez corriente" => "Ideal > 1.5",
        "Prueba ácida" => "Ideal > 1.0",
        "Endeudamiento total" => "Ideal < 60 % (0.6)",
        _ => ""
    };

    public string Status => (Valor, Threshold) switch
    {
        (decimal value, decimal ideal) when value != ideal =>
            (Nombre == "Endeudamiento total" ? value < ideal : value > ideal) ? "Favorable" : "Desfavorable",
        _ => ""
    };

    public string ValueText => Valor is decimal value ? $"{value:N2} {Unidad}" : "Sin datos";

    public string Explanation => Nombre switch
    {
        "Liquidez corriente" => "¿Puede pagar mis deudas a corto plazo?",
        "Prueba ácida" => "Liquidez sin contar inventario.",
        "Endeudamiento total" => "Porcentaje de la empresa financiada con deuda.",
        "Margen bruto" => "Porcentaje que queda después de costos.",
        "Margen neto" => "Porcentaje de las ventas que queda después de cubrir costos y gastos.",
        "Rentabilidad del patrimonio" => "Qué tan rentable es la utilidad comparada al patrimonio.",
        _ => ""
    };
}

public sealed record IndicatorMonth(string Label, decimal? Valor);

public static class AccountingIndicatorChart
{
    public static ReportLine ToLine(this AccountingIndicatorViewModel indicator) => new(
        indicator.Months.Select(month => month.Label).ToArray(), indicator.Months.Select(month => month.Valor).ToArray(),
        indicator.Unidad, indicator.Threshold, indicator.Ideal);
}
