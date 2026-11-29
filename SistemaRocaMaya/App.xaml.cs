using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace SistemaRocaMaya;

/*
Configura cultura hondureña y lenguaje visual al iniciar la aplicación.
Atributos:
Ninguno.
Métodos:
- OnStartup: Configura cultura y lenguaje hondureños.
*/
public partial class App : Application
{
    /* Configura cultura y lenguaje hondureños. */
    protected override void OnStartup(StartupEventArgs e)
    {
        var culture = CultureInfo.GetCultureInfo("es-HN");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(culture.Name)));
        base.OnStartup(e);
    }
}
