using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Services.Reports;

public sealed class ReportAppearance
{
    internal static ReportAppearance Institutional { get; } = new(false);
    internal static ReportAppearance Economy { get; } = new(true);

    private readonly bool _economy;

    private ReportAppearance(bool economy) => _economy = economy;

    internal string Header => Shade(RocaMayaTokens.Report.HeaderBackground);
    internal string OnHeader => RocaMayaTokens.Report.HeaderForeground;
    internal string Paper => RocaMayaTokens.Color.Surface.Default;
    internal string Ink => Shade(RocaMayaTokens.Color.Text.Primary);
    internal string Heading => Shade(RocaMayaTokens.Color.Brand.InstitutionalNavy);
    internal string Divider => Shade(RocaMayaTokens.Color.Border.Standard);
    internal string TableHeader => _economy ? "#EDEDED" : RocaMayaTokens.Report.Table.HeaderBackground;
    internal string TableHeaderText => Shade(RocaMayaTokens.Report.Table.HeaderForeground);
    internal string AlternateRow => _economy ? "#F7F7F7" : RocaMayaTokens.DataGrid.AlternateRowBackground;
    internal string Total => _economy ? "#EDEDED" : RocaMayaTokens.Color.Surface.Secondary;
    internal string LogoInk => _economy ? OnHeader : RocaMayaTokens.Color.Brand.Primary;

    internal string Shade(string color)
    {
        if (!_economy) return color;

        var value = Convert.ToInt32(color[1..], 16);
        var red = value >> 16;
        var green = (value >> 8) & 0xff;
        var blue = value & 0xff;
        var gray = (int)Math.Round(red * .2126 + green * .7152 + blue * .0722);
        return $"#{gray:X2}{gray:X2}{gray:X2}";
    }
}
