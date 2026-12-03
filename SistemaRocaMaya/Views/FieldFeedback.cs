using System.Windows;
using System.Windows.Controls;

namespace SistemaRocaMaya.Views;

public sealed class FieldFeedback : ContentControl
{
    public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(
        nameof(ErrorMessage), typeof(string), typeof(FieldFeedback), new PropertyMetadata(""));

    public string? ErrorMessage
    {
        get => (string?)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }
}
