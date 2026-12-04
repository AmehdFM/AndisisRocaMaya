using System.Windows;
using System.Windows.Media;

namespace SistemaRocaMaya.Assets;

/* Comparte los colores XAML con los gráficos y documentos generados desde C#. */
public static class BrandPalette
{
    private static readonly ResourceDictionary Palette = (ResourceDictionary)Application.LoadComponent(
        new Uri("/SistemaRocaMaya;component/Assets/ColorPalette.xaml", UriKind.Relative));

    public static string Hex(string name)
    {
        var color = (Color)Palette[$"RocaMaya{name}"];
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    public static SolidColorBrush Brush(string name) => (SolidColorBrush)Palette[$"RocaMaya{name}Brush"];
}
