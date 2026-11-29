using System.Globalization;
using System.Windows;
using System.Windows.Data;
using SistemaRocaMaya.Models;

namespace SistemaRocaMaya.Views;

/*
Invierte valores booleanos para adaptar estados visuales mediante enlaces unidireccionales.
Atributos:
Ninguno.
Métodos:
- Convert: Invierte estado booleano del enlace.
- ConvertBack: Impide modificar valores del origen.
*/
public class InverseBooleanConverter : IValueConverter
{
    /* Invierte estado booleano del enlace. */
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
    /* Impide modificar valores del origen. */
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/*
Determina visibilidad según coincidencias entre secciones seleccionadas y parámetros configurados.
Atributos:
Ninguno.
Métodos:
- Convert: Determina visibilidad según sección seleccionada.
- ConvertBack: Impide modificar valores del origen.
*/
public class SectionVisibilityConverter : IValueConverter
{
    /* Determina visibilidad según sección seleccionada. */
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        parameter?.ToString()?.Split('|').Contains(value?.ToString()) == true ? Visibility.Visible : Visibility.Collapsed;
    /* Impide modificar valores del origen. */
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/*
Presenta etiquetas legibles para valores enumerados dentro de enlaces visuales.
Atributos:
Ninguno.
Métodos:
- Convert: Convierte enumeraciones en etiquetas legibles.
- ConvertBack: Impide modificar valores del origen.
*/
public class EnumLabelConverter : IValueConverter
{
    /* Convierte enumeraciones en etiquetas legibles. */
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        TipoPago.Credito => "Crédito",
        _ => value?.ToString() ?? ""
    };
    /* Impide modificar valores del origen. */
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}

/*
Asigna símbolos visuales correspondientes a las secciones disponibles del sistema.
Atributos:
Ninguno.
Métodos:
- Convert: Convierte secciones en símbolos visuales.
- ConvertBack: Impide modificar valores del origen.
*/
public class SectionIconConverter : IValueConverter
{
    /* Convierte secciones en símbolos visuales. */
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value?.ToString() switch
    {
        "Resumen" => "▦",
        "Caja" or "Ventas" => "▣",
        "Clientes" or "Proveedores" => "♙",
        "Crédito" => "◷",
        "Inventario" or "Kardex PEPS" => "▤",
        "Compras" => "＋",
        "Configuración" => "⚙",
        _ => "≡"
    };
    /* Impide modificar valores del origen. */
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
