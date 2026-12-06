using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace SistemaRocaMaya.Views;

internal sealed class TourAdorner : Adorner
{
    private static readonly Brush Shade = new SolidColorBrush(Color.FromArgb(175, 12, 24, 38));
    private readonly Pen _spotlightBorder;
    private Rect _opening = Rect.Empty;
    private bool _outline;

    internal TourAdorner(FrameworkElement root) : base(root)
    {
        IsHitTestVisible = false;
        IsClipEnabled = true;
        _spotlightBorder = new Pen((Brush)root.FindResource("RocaMaya.Color.Brand.Bright.Brush"), 2);
    }

    internal void ShowSpotlight(Rect opening, bool outline)
    {
        if (opening == _opening && outline == _outline) return;
        _opening = opening;
        _outline = outline;
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        var backdrop = new RectangleGeometry(new Rect(RenderSize));
        if (_opening.IsEmpty)
        {
            drawingContext.DrawGeometry(Shade, null, backdrop);
            return;
        }

        var spotlight = new RectangleGeometry(_opening);
        drawingContext.DrawGeometry(Shade, null, new CombinedGeometry(GeometryCombineMode.Exclude, backdrop, spotlight));
        if (_outline)
            drawingContext.DrawRectangle(null, _spotlightBorder, _opening);
    }
}
