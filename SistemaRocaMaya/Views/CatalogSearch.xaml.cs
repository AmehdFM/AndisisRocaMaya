using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

public partial class CatalogSearch : UserControl
{
    public CatalogSearch() => InitializeComponent();

    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(CatalogSearch), new PropertyMetadata("Buscar"));

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
}
