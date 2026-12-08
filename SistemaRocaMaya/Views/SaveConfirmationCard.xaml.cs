using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SistemaRocaMaya.Views;

public partial class SaveConfirmationCard : UserControl
{
    public SaveConfirmationCard()
    {
        InitializeComponent();
        IsVisibleChanged += (_, e) =>
        {
            if (e.NewValue is false) Clear();
        };
        Unloaded += (_, _) => Clear();
    }

    internal void Show(string? message)
    {
        if (string.IsNullOrWhiteSpace(message) || Parent is not UIElement { IsVisible: true }) return;

        Message.Text = message;
        Visibility = Visibility.Visible;
        Dispatcher.InvokeAsync(() =>
        {
            if (IsVisible && AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
                UIElementAutomationPeer.CreatePeerForElement(Message)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }, DispatcherPriority.Loaded);
    }

    internal void Clear()
    {
        Visibility = Visibility.Collapsed;
        Message.Text = "";
    }
}
