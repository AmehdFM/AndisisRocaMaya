using System.Printing;
using System.Windows;
using System.Windows.Controls;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Report = SistemaRocaMaya.Assets.RocaMayaTokens.Report;

namespace SistemaRocaMaya.Services.Reports;

/*
Imprime documentos mediante imágenes paginadas respetando preferencias y capacidades disponibles.
Atributos:
Ninguno.
Métodos:
- Print(ReportDocument document): Imprime páginas según preferencias seleccionadas.
*/
public static class ReportPrintService
{
    /* Imprime páginas según preferencias seleccionadas. */
    public static bool Print(ReportDocument document)
    {
        var settings = new ImageGenerationSettings { RasterDpi = Report.RasterDpiReference };
        var pages = document.GenerateImages(settings).ToArray();
        if (pages.Length == 0) throw new InvalidOperationException("El reporte no contiene páginas.");

        var dialog = new PrintDialog
        {
            UserPageRangeEnabled = true,
            MinPage = 1,
            MaxPage = (uint)pages.Length,
            PageRange = new PageRange(1, pages.Length),
            PrintTicket = new PrintTicket
            {
                PageMediaSize = new PageMediaSize(PageMediaSizeName.NorthAmericaLetter),
                PageOrientation = document.IsLandscape ? PageOrientation.Landscape : PageOrientation.Portrait
            }
        };
        if (dialog.ShowDialog() != true) return false;

        var capabilities = dialog.PrintQueue.GetPrintCapabilities(dialog.PrintTicket);
        var landscape = dialog.PrintTicket.PageOrientation is PageOrientation.Landscape or PageOrientation.ReverseLandscape;
        var paperWidth = dialog.PrintTicket.PageMediaSize?.Width ?? 816;
        var paperHeight = dialog.PrintTicket.PageMediaSize?.Height ?? 1056;
        var pageSize = new System.Windows.Size(
            capabilities.OrientedPageMediaWidth ?? (landscape ? paperHeight : paperWidth),
            capabilities.OrientedPageMediaHeight ?? (landscape ? paperWidth : paperHeight));
        var area = capabilities.PageImageableArea;
        var printableArea = area is null
            ? new Rect(0, 0, dialog.PrintableAreaWidth, dialog.PrintableAreaHeight)
            : new Rect(area.OriginWidth, area.OriginHeight, area.ExtentWidth, area.ExtentHeight);
        var range = dialog.PageRangeSelection == PageRangeSelection.UserPages
            ? dialog.PageRange : new PageRange(1, pages.Length);
        if (dialog.PrintTicket.OutputColor is OutputColor.Grayscale or OutputColor.Monochrome)
            pages = document.InEconomyMode().GenerateImages(settings).ToArray();

        var paginator = new ReportPaginator(pages, pageSize, printableArea, range);
        dialog.PrintDocument(paginator, document.Title);
        return true;
    }
}
