using System.Globalization;
using System.Security;
using System.Text;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Services.Reports;

/*
Representa una serie numérica identificada para construir gráficos comparativos documentales.
Atributos:
- Name: Nombre identificador de serie gráfica.
- Values: Valores numéricos de serie gráfica.
Métodos:
Ninguno.
*/
public sealed record ReportChartSeries(string Name, IReadOnlyList<decimal> Values);

/*
Genera gráficos vectoriales paginados comparando series numéricas por categorías etiquetadas.
Atributos:
- Colors: Colores alternados para series gráficas.
- Title: Título visible del elemento documental.
- Labels: Etiquetas descriptivas de categorías gráficas.
- Series: Series numéricas comparadas mediante barras.
Métodos:
- RenderPages(): Genera gráficos paginando categorías disponibles.
- Render(int start, int count): Dibuja barras vectoriales por categoría.
- Y(decimal value): Convierte importe en coordenada vertical.
- Number(double value): Formatea coordenadas usando cultura invariable.
- Escape(string value): Escapa texto para contenido vectorial.
*/
public sealed record ReportChart(string Title, IReadOnlyList<string> Labels, IReadOnlyList<ReportChartSeries> Series)
{
    private static readonly string[] Colors =
    [
        BrandPalette.Hex("ChartBlue"), BrandPalette.Hex("ChartMint"), BrandPalette.Hex("ChartPeach"),
        BrandPalette.Hex("ChartLavender"), BrandPalette.Hex("ChartCoral"), BrandPalette.Hex("ChartCream"),
        BrandPalette.Hex("ChartSlate")
    ];

    /* Genera gráficos paginando categorías disponibles. */
    public IEnumerable<string> RenderPages()
    {
        if (Series.Count == 0 || Labels.Count == 0) yield break;
        for (var start = 0; start < Labels.Count; start += 12)
            yield return Render(start, Math.Min(12, Labels.Count - start));
    }

    /* Dibuja barras vectoriales por categoría. */
    private string Render(int start, int count)
    {
        var values = Series.SelectMany(series => series.Values.Skip(start).Take(count)).ToArray();
        var minimum = Math.Min(0m, values.Min());
        var maximum = Math.Max(0m, values.Max());
        if (maximum == minimum) maximum = minimum + 1m;
        /* Convierte importe en coordenada vertical. */
        double Y(decimal value) => 68 + (double)((maximum - value) / (maximum - minimum)) * 122;
        /* Formatea coordenadas usando cultura invariable. */
        static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
        /* Escapa texto para contenido vectorial. */
        static string Escape(string value) => SecurityElement.Escape(value) ?? "";
        var svg = new StringBuilder($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 720 240\" font-family=\"Lato\" font-size=\"10\" fill=\"{BrandPalette.Hex("ChartText")}\">");
        svg.Append($"<text x=\"0\" y=\"16\" font-size=\"14\" fill=\"{BrandPalette.Hex("BlackPrimary")}\">{Escape(Title)}</text>");
        for (var index = 0; index < Series.Count; index++)
        {
            var x = index * 210;
            svg.Append($"<rect x=\"{x}\" y=\"29\" width=\"9\" height=\"9\" fill=\"{Colors[index % Colors.Length]}\"/><text x=\"{x + 14}\" y=\"37\">{Escape(Series[index].Name)}</text>");
        }
        for (var tick = 0; tick <= 4; tick++)
        {
            var amount = minimum + (maximum - minimum) * tick / 4;
            var y = Number(Y(amount));
            svg.Append($"<path d=\"M 78,{y} H 712\" fill=\"none\" stroke=\"{BrandPalette.Hex("Divider")}\"/><text x=\"72\" y=\"{Number(Y(amount) + 3)}\" text-anchor=\"end\">{Escape(ReportDocument.FormatMoney(amount))}</text>");
        }
        var categoryWidth = 634d / count;
        var barWidth = Math.Min(24, categoryWidth / (Series.Count + 1));
        for (var category = 0; category < count; category++)
        {
            var center = 78 + categoryWidth * (category + 0.5);
            svg.Append($"<text x=\"{Number(center)}\" y=\"210\" text-anchor=\"middle\">{Escape(Labels[start + category])}</text>");
            for (var series = 0; series < Series.Count; series++)
            {
                var y = Y(Series[series].Values[start + category]);
                var zero = Y(0);
                var x = center - barWidth * Series.Count / 2 + series * barWidth;
                svg.Append($"<rect x=\"{Number(x)}\" y=\"{Number(Math.Min(y, zero))}\" width=\"{Number(barWidth - 2)}\" height=\"{Number(Math.Abs(y - zero))}\" fill=\"{Colors[series % Colors.Length]}\"/>");
            }
        }
        svg.Append($"<path d=\"M 78,68 V 190 M 78,{Number(Y(0))} H 712\" fill=\"none\" stroke=\"{BrandPalette.Hex("TextSecondary")}\"/></svg>");
        return svg.ToString();
    }
}
