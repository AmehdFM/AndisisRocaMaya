using System.Diagnostics;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Threading;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Views;

public partial class SuccessToast : UserControl
{
    private readonly DispatcherTimer _timer = new();
    private TimeSpan _remaining;
    private long _startedAt;
    private UIElement? _returnFocus;

    public SuccessToast()
    {
        InitializeComponent();
        _timer.Tick += (_, _) => Dismiss();
        MouseEnter += (_, _) => UpdateTimer();
        MouseLeave += (_, _) => UpdateTimer();
        PreviewGotKeyboardFocus += (_, e) =>
        {
            if (!IsKeyboardFocusWithin) _returnFocus = e.OldFocus as UIElement;
        };
        IsKeyboardFocusWithinChanged += (_, _) => UpdateTimer();
        Unloaded += (_, _) => Dismiss();
    }

    internal void Show(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return;

        _timer.Stop();
        _remaining = TimeSpan.FromMilliseconds(RocaMayaTokens.Toast.DurationMs.Success);
        Message.Text = message;
        Visibility = Visibility.Visible;
        UpdateTimer();
        Dispatcher.InvokeAsync(() =>
        {
            if (IsVisible && AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
                UIElementAutomationPeer.CreatePeerForElement(Message)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }, DispatcherPriority.Loaded);
    }

    internal void Dismiss()
    {
        _timer.Stop();
        Visibility = Visibility.Collapsed;
        _returnFocus = null;
    }

    private void Dismiss_Click(object sender, RoutedEventArgs e)
    {
        var returnFocus = IsKeyboardFocusWithin ? _returnFocus : null;
        Dismiss();
        if (returnFocus is { IsVisible: true, IsEnabled: true })
            returnFocus.Focus();
    }

    private void UpdateTimer()
    {
        if (Visibility != Visibility.Visible) return;
        if (IsMouseOver || IsKeyboardFocusWithin)
        {
            if (!_timer.IsEnabled) return;
            _timer.Stop();
            _remaining -= Stopwatch.GetElapsedTime(_startedAt);
        }
        else if (!_timer.IsEnabled)
        {
            if (_remaining <= TimeSpan.Zero)
            {
                Dismiss();
                return;
            }

            _timer.Interval = _remaining;
            _startedAt = Stopwatch.GetTimestamp();
            _timer.Start();
        }
    }
}
