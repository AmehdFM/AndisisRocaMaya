using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace SistemaRocaMaya.Views;

internal sealed class TourAdorner : Adorner
{
    private static readonly Brush Shade = new SolidColorBrush(Color.FromArgb(175, 12, 24, 38));
    private readonly Border _card;
    private readonly Pen _spotlightBorder;
    private readonly TextBlock _title = new() { FontWeight = FontWeights.SemiBold, FontSize = 20, TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _description = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 16) };
    private FrameworkElement? _spotlight;
    private Rect _opening = Rect.Empty;
    private bool _allowSpotlightInput;

    internal Button ExitButton { get; }
    internal Button ContinueButton { get; }

    internal TourAdorner(FrameworkElement root, Action exit, Action advance) : base(root)
    {
        IsClipEnabled = true;
        _spotlightBorder = new Pen((Brush)root.FindResource("RocaMaya.Color.Brand.Bright.Brush"), 2);
        ExitButton = new Button { Content = "Salir del recorrido", Style = (Style)root.FindResource("ModuleFilterButton") };
        ContinueButton = new Button
        {
            Style = (Style)root.FindResource("ModuleFilterPrimaryButton"),
            Margin = new Thickness(8, 0, 0, 0)
        };
        ExitButton.Click += (_, _) => exit();
        ContinueButton.Click += (_, _) => advance();

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(ExitButton);
        buttons.Children.Add(ContinueButton);
        var content = new StackPanel();
        content.Children.Add(_title);
        content.Children.Add(_description);
        content.Children.Add(buttons);

        _card = new Border
        {
            Width = 364,
            Background = (Brush)root.FindResource("RocaMaya.Color.Surface.Default.Brush"),
            BorderBrush = (Brush)root.FindResource("RocaMaya.Color.Border.Standard.Brush"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(16),
            Child = content
        };
        TextElement.SetForeground(_card, (Brush)root.FindResource("RocaMaya.Color.Text.Primary.Brush"));
        TextElement.SetFontFamily(_card, (FontFamily)root.FindResource("RocaMaya.Typography.Family"));
        AddVisualChild(_card);
        AutomationProperties.SetLiveSetting(_description, AutomationLiveSetting.Polite);
    }

    internal void Show(string title, string description, FrameworkElement? spotlight,
        bool allowSpotlightInput = false, string? nextLabel = null)
    {
        _title.Text = title;
        _description.Text = description;
        AutomationProperties.SetHelpText(ExitButton, $"{title}. {description}");
        AutomationProperties.SetHelpText(ContinueButton, $"{title}. {description}");
        ContinueButton.Content = nextLabel;
        ContinueButton.Visibility = nextLabel is null ? Visibility.Collapsed : Visibility.Visible;
        _spotlight = spotlight;
        _allowSpotlightInput = allowSpotlightInput;
        RefreshSpotlight();
        FocusAction();
    }

    internal void FocusAction() =>
        (ContinueButton.IsVisible ? ContinueButton : ExitButton).Focus();

    internal void RefreshSpotlight()
    {
        var opening = Rect.Empty;
        if (_spotlight is { IsVisible: true } spotlight &&
            (ReferenceEquals(spotlight, AdornedElement) || spotlight.IsDescendantOf(AdornedElement)))
        {
            opening = spotlight.TransformToAncestor(AdornedElement)
                .TransformBounds(new Rect(spotlight.RenderSize));
            opening.Intersect(new Rect(AdornedElement.RenderSize));
        }

        if (opening == _opening) return;
        _opening = opening;
        InvalidateVisual();
    }

    protected override int VisualChildrenCount => 1;
    protected override Visual GetVisualChild(int index) =>
        index == 0 ? _card : throw new ArgumentOutOfRangeException(nameof(index));

    protected override Size MeasureOverride(Size constraint)
    {
        _card.Measure(constraint);
        return AdornedElement.RenderSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var size = _card.DesiredSize;
        _card.Arrange(new Rect(Math.Max(0, finalSize.Width - size.Width - 24),
            Math.Max(0, finalSize.Height - size.Height - 24), size.Width, size.Height));
        return finalSize;
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        var bounds = new Rect(RenderSize);
        // Keep the clear area hit-testable until the step explicitly permits input.
        drawingContext.DrawRectangle(Brushes.Transparent, null, bounds);
        var backdrop = new RectangleGeometry(bounds);
        if (_opening.IsEmpty)
        {
            drawingContext.DrawGeometry(Shade, null, backdrop);
            return;
        }

        var spotlight = new RectangleGeometry(_opening);
        drawingContext.DrawGeometry(Shade, null, new CombinedGeometry(GeometryCombineMode.Exclude, backdrop, spotlight));
        if (_allowSpotlightInput)
            drawingContext.DrawRectangle(null, _spotlightBorder, _opening);
    }

    protected override HitTestResult? HitTestCore(PointHitTestParameters parameters) =>
        _allowSpotlightInput && _opening.Contains(parameters.HitPoint)
            ? null
            : new PointHitTestResult(this, parameters.HitPoint);
}
