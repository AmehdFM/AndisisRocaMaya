using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation.Peers;
using System.Windows.Threading;

namespace SistemaRocaMaya.Views;

public sealed class FieldFeedback : ContentControl
{
    public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(
        nameof(ErrorMessage), typeof(string), typeof(FieldFeedback), new PropertyMetadata("", NotifyError));

    private static void NotifyError(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (sender is not FieldFeedback feedback || args.NewValue is not string message ||
            string.IsNullOrWhiteSpace(message) || !AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged)) return;

        feedback.Dispatcher.InvokeAsync(() =>
        {
            if (feedback.ErrorMessage == message && feedback.GetTemplateChild("ErrorText") is TextBlock { IsVisible: true } text)
                UIElementAutomationPeer.CreatePeerForElement(text)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }, DispatcherPriority.Loaded);
    }

    public string? ErrorMessage
    {
        get => (string?)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }
}
