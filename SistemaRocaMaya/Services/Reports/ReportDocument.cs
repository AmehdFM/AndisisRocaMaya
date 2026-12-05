using System.Globalization;
using System.IO;
using System.Reflection;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Services.Reports;

/*
Define estructura documental compartida con encabezados empresariales, contenido y paginación.
Atributos:
- Blue: Color azul del diseño documental.
- PaleBlue: Color claro para destacados documentales.
- Divider: Color utilizado para separadores documentales.
- Logo: Contenido vectorial del logotipo empresarial.
- Culture: Cultura utilizada para formatear importes.
- _companyName: Nombre empresarial mostrado en documento.
- _period: Período representado dentro del documento.
- Title: Título visible del elemento documental.
- IsLandscape: Indica orientación horizontal del documento.
Métodos:
- ReportDocument(): Configura licencia documental comunitaria requerida.
- ReportDocument(string companyName, string title, string period, bool landscape = false): Inicializa identificación y orientación documental.
- GetMetadata(): Obtiene título y autor documental.
- Compose(IDocumentContainer container): Compone páginas con estructura empresarial.
- ComposeContent(IContainer container): Compone contenido específico del documento.
- FormatMoney(decimal amount): Formatea importe monetario según cultura.
- LoadLogo(): Carga logotipo desde recurso incrustado.
*/
public abstract class ReportDocument : IDocument
{
    protected static readonly string Blue = BrandPalette.Hex("Action");
    protected static readonly string PaleBlue = BrandPalette.Hex("BlueSurface");
    protected static readonly string Divider = BrandPalette.Hex("Border");
    private static readonly string Logo = LoadLogo();
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-HN");
    private readonly string _companyName;
    private readonly string _period;

    public string Title { get; }
    public bool IsLandscape { get; }

    /* Configura licencia documental comunitaria requerida. */
    static ReportDocument()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /* Inicializa identificación y orientación documental. */
    protected ReportDocument(string companyName, string title, string period, bool landscape = false)
    {
        _companyName = companyName;
        _period = period;
        Title = title;
        IsLandscape = landscape;
    }

    /* Obtiene título y autor documental. */
    public DocumentMetadata GetMetadata() => new() { Title = Title, Author = _companyName };

    /* Compone páginas con estructura empresarial. */
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(IsLandscape ? PageSizes.Letter.Landscape() : PageSizes.Letter);
            page.PageColor(RocaMayaTokens.Color.Surface.Default);
            page.Margin(36);
            page.DefaultTextStyle(style => style.FontSize(10).FontColor(RocaMayaTokens.Color.Brand.BlackPrimary));
            page.Header().PaddingBottom(16).Column(column =>
            {
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text(Title).FontSize(19).SemiBold();
                    row.ConstantItem(105).Svg(Logo).FitWidth();
                });
                column.Item().PaddingTop(6).Text(_companyName);
                column.Item().PaddingTop(4).Text(_period).FontColor(Blue);
                column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Divider);
            });
            page.Content().Element(ComposeContent);
            page.Footer().PaddingTop(10).BorderTop(1).BorderColor(Divider).PaddingTop(6).Row(row =>
            {
                row.RelativeItem().Text(_companyName).FontSize(8).FontColor(Blue);
                row.AutoItem().Text(text =>
                {
                    text.DefaultTextStyle(style => style.FontSize(8));
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });
    }

    /* Compone contenido específico del documento. */
    protected abstract void ComposeContent(IContainer container);

    /* Formatea importe monetario según cultura. */
    internal static string FormatMoney(decimal amount) => $"L {amount.ToString("N2", Culture)}";

    /* Carga logotipo desde recurso incrustado. */
    private static string LoadLogo()
    {
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("SistemaRocaMaya.Assets.ReportWordmark.svg")
            ?? throw new InvalidOperationException("No se encontró el logotipo del reporte.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Replace("currentColor", RocaMayaTokens.Color.Brand.Primary);
    }
}
