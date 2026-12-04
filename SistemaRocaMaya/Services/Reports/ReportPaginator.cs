using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Services.Reports;

/*
Adapta imágenes documentales al área imprimible respetando rangos seleccionados previamente.
Atributos:
- _pages: Imágenes correspondientes a páginas generadas.
- _printableArea: Región disponible para imprimir imágenes.
- _firstPage: Índice inicial del rango seleccionado.
- IsPageCountValid: Indica cantidad de páginas definitiva.
- PageCount: Cantidad de páginas del rango.
- PageSize: Dimensiones configuradas del papel seleccionado.
- Source: Origen documental ausente para imágenes.
Métodos:
- ReportPaginator(IReadOnlyList<byte[]> pages, Size pageSize, Rect printableArea, PageRange range): Inicializa paginación validando dimensiones imprimibles.
- GetPage(int pageNumber): Escala imagen centrando página imprimible.
*/
public class ReportPaginator : DocumentPaginator
{
    private readonly IReadOnlyList<byte[]> _pages;
    private readonly Rect _printableArea;
    private readonly int _firstPage;

    /* Inicializa paginación validando dimensiones imprimibles. */
    public ReportPaginator(IReadOnlyList<byte[]> pages, Size pageSize, Rect printableArea, PageRange range)
    {
        if (range.PageFrom < 1 || range.PageTo < range.PageFrom || range.PageFrom > pages.Count)
            throw new ArgumentException("El rango de páginas no es válido.");
        if (pageSize.Width <= 0 || pageSize.Height <= 0 || printableArea.Width <= 0 || printableArea.Height <= 0)
            throw new InvalidOperationException("La impresora no proporcionó un tamaño de página válido.");

        _pages = pages;
        _printableArea = printableArea;
        _firstPage = range.PageFrom - 1;
        PageCount = Math.Min(range.PageTo, pages.Count) - _firstPage;
        PageSize = pageSize;
    }

    public override bool IsPageCountValid => true;
    public override int PageCount { get; }
    public override Size PageSize { get; set; }
    public override IDocumentPaginatorSource? Source => null;

    /* Escala imagen centrando página imprimible. */
    public override DocumentPage GetPage(int pageNumber)
    {
        if (pageNumber < 0 || pageNumber >= PageCount) return DocumentPage.Missing;

        using var stream = new MemoryStream(_pages[_firstPage + pageNumber]);
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.StreamSource = stream;
        image.EndInit();
        image.Freeze();

        var scale = Math.Min(_printableArea.Width / image.PixelWidth, _printableArea.Height / image.PixelHeight);
        var width = image.PixelWidth * scale;
        var height = image.PixelHeight * scale;
        var target = new Rect(_printableArea.X + (_printableArea.Width - width) / 2,
            _printableArea.Y + (_printableArea.Height - height) / 2, width, height);
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            drawing.DrawRectangle(BrandPalette.Brush("White"), null, new Rect(PageSize));
            drawing.DrawImage(image, target);
        }
        return new DocumentPage(visual, PageSize, new Rect(PageSize), target);
    }
}
