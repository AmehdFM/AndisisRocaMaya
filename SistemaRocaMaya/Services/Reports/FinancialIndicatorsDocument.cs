using System.Globalization;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Services.Reports;

/*
Presenta indicadores financieros calculados mediante tablas documentales con unidades correspondientes.
Atributos:
- companyName: Nombre empresarial mostrado en documento.
- from: Fecha inicial del período informado.
- to: Fecha final del período informado.
- indicators: Indicadores financieros presentados mediante tabla.
Métodos:
- FinancialIndicatorsDocument(string companyName, DateOnly from, DateOnly to, IReadOnlyList<IndicadorFinanciero> indicators): Configura tabla de indicadores financieros.
*/
public class FinancialIndicatorsDocument(string companyName, DateOnly from, DateOnly to,
    IReadOnlyList<IndicadorFinanciero> indicators)
    : TableReportDocument(companyName, "Indicadores financieros", $"{from:dd/MM/yyyy} – {to:dd/MM/yyyy}",
        [new("Indicador", 2), new("Valor", 1, true), new("Unidad")],
        indicators.Select(indicator => new ReportRow(
            [indicator.Nombre, indicator.Valor?.ToString("N2", CultureInfo.GetCultureInfo("es-HN")) ?? "Sin dato",
                indicator.Unidad])).ToArray(),
        notes: ["Sin dato: no existe una base positiva para calcular el indicador."])
{
}
