using QuestPDF.Fluent;

namespace SistemaRocaMaya.Services.Reports;

public sealed record IndicatorPoint(string Label, decimal? Value);

public sealed record IndicatorSummary(string Name, decimal? Value, string Unit, string Meaning, string Reference,
    decimal? Threshold, bool LowerIsBetter, IReadOnlyList<IndicatorPoint> Points);

/// <summary>Indicadores financieros en una página: tres cifras clave, lectura en texto y dos gráficos.</summary>
public class FinancialIndicatorsDocument(ReportIssuer issuer, DateOnly from, DateOnly to,
    IReadOnlyList<IndicatorSummary> indicators)
    : SummaryReportDocument(issuer, "Indicadores financieros", $"{from:dd/MM/yyyy} – {to:dd/MM/yyyy}")
{
    private static readonly string[] KeyNames = ["Liquidez corriente", "Endeudamiento total", "Margen neto"];

    protected override void ComposeSummary(ColumnDescriptor column, ReportAppearance appearance)
    {
        var key = KeyNames.Select(name => indicators.FirstOrDefault(indicator => indicator.Name == name)).OfType<IndicatorSummary>().ToList();
        foreach (var indicator in indicators) if (key.Count < 3 && !key.Contains(indicator)) key.Add(indicator);
        Cards(column, appearance, key.Select(indicator => new ReportCard(indicator.Name, Value(indicator),
            indicator.Reference.Length > 0 ? indicator.Reference : indicator.Meaning)).ToArray());

        var judged = indicators.Where(indicator => indicator.Threshold.HasValue && indicator.Value.HasValue).ToArray();
        var met = judged.Where(Meets).ToArray();
        var summary = new List<string>();
        if (judged.Length == 0)
            summary.Add("Todavía no hay datos suficientes para evaluar la salud financiera en este período. Sin dato significa que no existe una base positiva para calcular el indicador.");
        else
        {
            summary.Add($"De los {judged.Length} indicadores que tienen una meta, {met.Length} la cumplen." +
                (met.Length < judged.Length
                    ? " Requieren atención: " + string.Join("; ", judged.Where(indicator => !Meets(indicator))
                        .Select(indicator => $"{indicator.Name.ToLowerInvariant()} está en {Value(indicator)} y la meta es {indicator.Reference.ToLowerInvariant()}")) + "."
                    : " La empresa está dentro de lo esperado."));
        }
        Section(column, appearance, "Resumen del período", summary);

        Section(column, appearance, "Qué dice cada indicador", indicators.Select(Describe).ToArray());

        var lines = indicators.Where(indicator => indicator.Points.Any(point => point.Value.HasValue))
            .OrderByDescending(indicator => indicator.Threshold.HasValue).Take(2).ToArray();
        Charts(column, lines.Select(indicator => Line(appearance, indicator.Name, ToLine(indicator))).ToArray());
    }

    /// <summary>Misma línea que muestra la pantalla de Contabilidad para el indicador.</summary>
    internal static ReportLine ToLine(IndicatorSummary indicator) => new(
        indicator.Points.Select(point => point.Label).ToArray(), indicator.Points.Select(point => point.Value).ToArray(),
        indicator.Unit, indicator.Threshold, indicator.Reference);

    private static bool Meets(IndicatorSummary indicator) =>
        indicator.Value is { } value && indicator.Threshold is { } threshold
        && (indicator.LowerIsBetter ? value <= threshold : value >= threshold);

    private static string Value(IndicatorSummary indicator) => indicator.Value is { } value
        ? $"{value.ToString("N2", Culture)} {indicator.Unit}" : "Sin dato";

    private static string Describe(IndicatorSummary indicator)
    {
        var text = $"{indicator.Name}: {Value(indicator)}. {indicator.Meaning}";
        if (indicator.Value is not { } value) return text;
        if (indicator.Threshold.HasValue)
            text += Meets(indicator) ? " Cumple la meta." : $" No cumple la meta ({indicator.Reference.ToLowerInvariant()}).";
        if (indicator.Points.Count >= 2 && indicator.Points[^2].Value is { } before)
        {
            var difference = value - before;
            var unit = indicator.Unit == "%" ? "puntos" : indicator.Unit;
            text += difference == 0m ? $" Sin cambio frente a {indicator.Points[^2].Label}."
                : $" {(difference > 0m ? "Subió" : "Bajó")} {Math.Abs(difference).ToString("N2", Culture)} {unit} frente a {indicator.Points[^2].Label}.";
        }
        return text;
    }
}
