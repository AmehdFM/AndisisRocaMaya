namespace SistemaRocaMaya.ViewModels;

/*
Presenta valores financieros mensuales junto con referencias visuales y explicaciones.

Atributos:
- Threshold: Indica referencia visual del ratio.
- ThresholdLabel: Presenta referencia con unidad correspondiente.
- ChartMessage: Informa ausencia de valores calculables.
- Explanation: Explica fórmula del ratio financiero.
- Nombre: Identifica nombre del indicador financiero.
- Valor: Conserva valor calculado del indicador.
- Unidad: Identifica unidad del indicador financiero.
- Months: Agrupa valores mensuales del indicador.

Métodos:
Ninguno.
*/
public sealed record AccountingIndicatorViewModel(string Nombre, decimal? Valor, string Unidad,
    IReadOnlyList<IndicatorMonth> Months)
{
    public decimal? Threshold => Nombre switch
    {
        "Liquidez corriente" => 1.5m,
        "Prueba ácida" => 1m,
        "Endeudamiento" => 60m,
        _ => null
    };

    public string ThresholdLabel => Threshold is decimal value ? $"Referencia: {value:N2} {Unidad}" : "";

    public string ChartMessage => Months.All(month => month.Valor is null)
        ? "Sin datos suficientes para calcular este ratio." : "";

    public string Explanation => Nombre switch
    {
        "Margen bruto" => "Ingresos menos costo de ventas, dividido entre ingresos, por 100.",
        "Margen neto" => "Utilidad neta dividida entre ingresos, por 100.",
        "Liquidez corriente" => "Activos corrientes divididos entre pasivos corrientes al cierre de cada mes.",
        "Prueba ácida" => "Activos corrientes menos inventario, dividido entre pasivos corrientes al cierre de cada mes.",
        "Endeudamiento" => "Pasivos divididos entre activos al cierre de cada mes, por 100.",
        "Rentabilidad del patrimonio" => "Utilidad neta del mes dividida entre patrimonio al cierre, por 100.",
        "Rotación de inventario" => "Costo de ventas del mes dividido entre el inventario promedio de apertura y cierre.",
        _ => ""
    };
}

/*
Representa mensualmente un ratio financiero con valor, etiqueta y unidad.

Atributos:
- Value: Presenta valor mensual con unidad.
- Label: Identifica mes del valor calculado.
- Valor: Conserva valor calculado del indicador.
- Unidad: Identifica unidad del indicador financiero.

Métodos:
Ninguno.
*/
public sealed record IndicatorMonth(string Label, decimal? Valor, string Unidad)
{
    public string Value => Valor is decimal value ? $"{value:N2} {Unidad}" : "—";
}
