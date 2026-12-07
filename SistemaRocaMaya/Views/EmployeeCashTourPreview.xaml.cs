using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

public partial class EmployeeCashTourPreview : UserControl
{
    public EmployeeCashTourPreview() => InitializeComponent();

    internal FrameworkElement ShowControl(string control)
    {
        var opening = control is nameof(ExampleOpen) or nameof(ExampleOpeningCount);
        OpeningExample.Visibility = opening ? Visibility.Visible : Visibility.Collapsed;
        SaleExample.Visibility = opening ? Visibility.Collapsed : Visibility.Visible;
        ExampleOpeningCount.Visibility = control == nameof(ExampleOpeningCount) ? Visibility.Visible : Visibility.Collapsed;
        ExampleCartItem.Visibility = control == nameof(ExampleAdd) ? Visibility.Collapsed : Visibility.Visible;
        ExampleTotal.Text = control == nameof(ExampleAdd) ? "Total: L 0.00" : "Total: L 35.00";
        Visibility = Visibility.Visible;

        return (FrameworkElement)FindName(control);
    }
}
