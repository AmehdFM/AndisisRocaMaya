namespace SistemaRocaMaya.Services.Reports;

/*
Representa una serie numérica identificada para construir gráficos comparativos.
Atributos:
- Name: Nombre identificador de serie gráfica.
- Values: Valores numéricos de serie gráfica.
Métodos:
Ninguno.
*/
public sealed record ReportChartSeries(string Name, IReadOnlyList<decimal> Values);

/*
Describe un gráfico de barras que comparten las pantallas y los informes (se dibuja con ChartPlotter).
Atributos:
- Title: Título visible del gráfico.
- Labels: Etiquetas descriptivas de categorías gráficas.
- Series: Series numéricas comparadas mediante barras.
- Subtitle: Aclaración opcional bajo el título.
- Unit: Unidad del eje vertical.
- ValueLabels: Texto opcional sobre cada barra (una sola serie).
- CategoryColors: Color propio de cada categoría (una sola serie).
Métodos:
Ninguno.
*/
public sealed record ReportChart(string Title, IReadOnlyList<string> Labels, IReadOnlyList<ReportChartSeries> Series)
{
    public string? Subtitle { get; init; }
    public string Unit { get; init; } = "Lempiras";
    public IReadOnlyList<string>? ValueLabels { get; init; }
    public IReadOnlyList<string>? CategoryColors { get; init; }
    public bool Horizontal { get; init; }
}

/*
Describe una línea mensual con referencia opcional, como la de cada indicador financiero.
Atributos:
- Labels: Etiquetas de cada punto.
- Values: Valores de cada punto; null cuando no hay dato.
- Unit: Unidad del eje vertical.
- Reference: Meta que se dibuja como línea punteada.
- ReferenceText: Texto de la meta en la leyenda.
Métodos:
Ninguno.
*/
public sealed record ReportLine(IReadOnlyList<string> Labels, IReadOnlyList<decimal?> Values, string Unit,
    decimal? Reference = null, string? ReferenceText = null)
{
    public const string SeriesText = "Histórico mensual y consulta";
}
