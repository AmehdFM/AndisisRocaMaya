using System.Globalization;
using System.IO;
using System.Text;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaRocaMaya.Assets;
using Report = SistemaRocaMaya.Assets.RocaMayaTokens.Report;

namespace SistemaRocaMaya.Services.Reports;

public sealed record ReportIssuer(string Name, string? TaxId = null, string? Address = null,
    string? Phone = null, string? PreparedBy = null);

/// <summary>Compone la identificación institucional y la paginación de los documentos.</summary>
public abstract class ReportDocument : IDocument
{
    private static readonly string Logo = LoadLogo();
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("es-HN");
    private static readonly Lazy<string> Font = new(ResolveFont);

    private readonly ReportIssuer _issuer;
    private readonly string _period;
    private readonly DateTimeOffset _createdAt = DateTimeOffset.Now;
    private bool HasExtendedCriteria => _period.Length > 180 || _period.Contains('\n');
    private string HeaderCriteria => HasExtendedCriteria ? "Criterios aplicados al inicio del informe" : _period;

    public string Title { get; }
    public bool IsLandscape { get; }
    public string FileName => $"RocaMaya_{FileTitle(Title)}_{_createdAt:yyyy-MM-dd}.pdf";
    protected virtual int? RecordCount => null;
    protected virtual string? CurrencyLabel => "Moneda: HNL (L)";
    internal static string DocumentFont => Font.Value;

    static ReportDocument()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = true;
    }

    protected ReportDocument(string companyName, string title, string period, bool landscape = false)
        : this(new ReportIssuer(companyName), title, period, landscape) { }

    protected ReportDocument(ReportIssuer issuer, string title, string period, bool landscape = false)
    {
        _issuer = issuer;
        _period = period;
        Title = title;
        IsLandscape = landscape;
    }

    public DocumentMetadata GetMetadata() => new() { Title = Title, Author = _issuer.Name };

    public void Compose(IDocumentContainer container) => Compose(container, ReportAppearance.Institutional);

    internal IDocument InEconomyMode() => new EconomyDocument(this);

    private void Compose(IDocumentContainer container, ReportAppearance appearance)
    {
        container.Page(page =>
        {
            page.Size(IsLandscape ? PageSizes.Letter.Landscape() : PageSizes.Letter);
            page.PageColor(appearance.Paper);
            page.Margin(Report.MarginMm, Unit.Millimetre);
            page.DefaultTextStyle(style => style.FontFamily(DocumentFont)
                .FontSize(Report.Typography.Body.SizePt).FontColor(appearance.Ink));

            page.Header().PaddingBottom(Report.HeaderContentGapMm, Unit.Millimetre).Column(header =>
            {
                header.Item().ShowOnce().Element(box => ComposeHeader(box, appearance, compact: false));
                header.Item().SkipOnce().Element(box => ComposeHeader(box, appearance, compact: true));
            });
            page.Content().Column(content =>
            {
                if (HasExtendedCriteria)
                    content.Item().PaddingBottom(Report.SectionGapMm, Unit.Millimetre)
                        .Text(_period).FontSize(Report.Typography.Metadata.SizePt);
                content.Item().Element(box => ComposeContent(box, appearance));
            });
            page.Footer().PaddingTop(Report.ContentFooterGapMm, Unit.Millimetre)
                .BorderTop((float)Report.FooterDividerPt).BorderColor(appearance.Divider)
                .MinHeight(Report.FooterHeightMm, Unit.Millimetre).AlignMiddle()
                .DefaultTextStyle(style => style.FontSize(Report.FooterFontPt).FontColor(appearance.Heading))
                .Row(row =>
                {
                    row.RelativeItem().Text(_issuer.Name);
                    row.AutoItem().Text(text =>
                    {
                        text.Span("Página ");
                        text.CurrentPageNumber();
                        text.Span(" de ");
                        text.TotalPages();
                    });
                });
        });
    }

    private void ComposeHeader(IContainer container, ReportAppearance appearance, bool compact)
    {
        var logoBox = compact ? Report.LogoBoxesMm.Compact : Report.LogoBoxesMm.Normal;
        container.Background(appearance.Header)
            .Padding(Report.SectionGapMm, Unit.Millimetre)
            .DefaultTextStyle(style => style.FontColor(appearance.OnHeader)
                .FontSize(Report.Typography.Metadata.SizePt))
            .Row(row =>
            {
                row.Spacing(Report.SectionGapMm, Unit.Millimetre);
                row.RelativeItem().Column(column =>
                {
                    if (compact)
                    {
                        column.Item().Text(Title).FontSize(Report.Typography.Subsection.SizePt).SemiBold();
                        column.Item().Text(HeaderCriteria);
                        return;
                    }

                    column.Item().Text(Title).FontSize(Report.Typography.Title.SizePt).Bold();
                    column.Item().Text(_issuer.Name).FontSize(Report.Typography.Subtitle.SizePt).Medium();
                    column.Item().Text(HeaderCriteria);
                    var contact = string.Join(" · ", new[]
                    {
                        string.IsNullOrWhiteSpace(_issuer.TaxId) ? null : $"RTN: {_issuer.TaxId}",
                        _issuer.Address,
                        string.IsNullOrWhiteSpace(_issuer.Phone) ? null : $"Tel.: {_issuer.Phone}",
                    }.Where(value => !string.IsNullOrWhiteSpace(value)));
                    if (contact.Length > 0)
                        column.Item().Text(contact);

                    column.Item().Text(string.Join(" · ", new[]
                    {
                        CurrencyLabel,
                        RecordCount is { } count ? $"Registros: {count:N0}" : null,
                        $"Emitido: {_createdAt:dd/MM/yyyy HH:mm}",
                        string.IsNullOrWhiteSpace(_issuer.PreparedBy) ? null : $"Usuario: {_issuer.PreparedBy}"
                    }.Where(value => value is not null)));
                });

                row.ConstantItem(logoBox[0], Unit.Millimetre).AlignMiddle()
                    .Height(logoBox[1], Unit.Millimetre)
                    .Svg(Logo.Replace("currentColor", appearance.LogoInk)).FitArea();
            });
    }

    protected abstract void ComposeContent(IContainer container, ReportAppearance appearance);

    internal static string FormatMoney(decimal amount) => $"L {amount.ToString("N2", Culture)}";

    private static string FileTitle(string title)
    {
        var safe = string.Concat(title.Normalize(NormalizationForm.FormD).Where(character =>
            CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark));
        return string.Join('_', safe.Split([' ', .. Path.GetInvalidFileNameChars()], StringSplitOptions.RemoveEmptyEntries));
    }

    private static string ResolveFont()
    {
        var families = FontManager.GetRegisteredFonts().Concat(FontManager.GetSystemFonts())
            .Select(font => font.FamilyName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return families.Contains(RocaMayaTokens.Typography.Family) ? RocaMayaTokens.Typography.Family
            : families.Contains(RocaMayaTokens.Typography.ReportFallback) ? RocaMayaTokens.Typography.ReportFallback
            : "Lato";
    }

    private static string LoadLogo()
    {
        using var stream = typeof(ReportDocument).Assembly.GetManifestResourceStream("SistemaRocaMaya.Assets.ReportWordmark.svg")
            ?? throw new InvalidOperationException("No se encontró el logotipo del reporte.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private sealed class EconomyDocument(ReportDocument source) : IDocument
    {
        public DocumentMetadata GetMetadata() => source.GetMetadata();
        public void Compose(IDocumentContainer container) => source.Compose(container, ReportAppearance.Economy);
    }
}
