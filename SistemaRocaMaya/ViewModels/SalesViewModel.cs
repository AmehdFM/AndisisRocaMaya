using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

/* Presenta aperturas por mes, facturas de la sesión y su resumen de efectivo. */
public partial class SalesViewModel : ViewModelBase
{
    private readonly ICajaService _cajaService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;
    private IReadOnlyList<SesionCaja> _sessions = [];

    [ObservableProperty]
    private DateTime? _selectedMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedSession))]
    private SesionCaja? _selectedSession;

    public ObservableCollection<DateTime> Months { get; } = [];
    public ObservableCollection<SesionCaja> CashSessions { get; } = [];
    public ObservableCollection<VentaSesion> Sales { get; } = [];
    public bool HasSelectedSession => SelectedSession is not null;
    private decimal CashTotal => Sales.Where(row => row.TipoPago is "Contado" or "Abono").Sum(row => row.Total);
    public string InitialFundText => Money(SelectedSession?.MontoInicial ?? 0m);
    public string CashTotalText => Money(CashTotal);
    public string NetCashText => Money((SelectedSession?.MontoEsperado ?? 0m) -
        (SelectedSession?.MontoInicial ?? 0m));
    public string ExpectedText => Money(SelectedSession?.MontoEsperado ?? 0m);
    public string CountedText => SelectedSession?.MontoRealContado is decimal counted ? Money(counted) : "Pendiente";

    public SalesViewModel(ICajaService cajaService, IReporteService reporteService,
        IConfiguracionService configuracionService, IAutenticacionService authentication) : base(authentication)
    {
        _cajaService = cajaService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
    }

    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        _sessions = await _cajaService.ObtenerSesionesAsync(DateOnly.MinValue, DateOnly.MaxValue);
        var currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var selected = SelectedMonth ?? currentMonth;
        var months = _sessions.Where(s => s.Fecha.HasValue)
            .Select(s => new DateTime(s.Fecha!.Value.Year, s.Fecha.Value.Month, 1))
            .Append(currentMonth).Distinct().OrderByDescending(month => month).ToArray();
        ReplaceItems(Months, months);
        SelectedMonth = months.Contains(selected) ? selected : currentMonth;
        FilterSessions();
    });

    partial void OnSelectedMonthChanged(DateTime? value) => FilterSessions();

    partial void OnSelectedSessionChanged(SesionCaja? value)
    {
        Sales.Clear();
        NotifySummary();
    }

    private void FilterSessions()
    {
        SelectedSession = null;
        ReplaceItems(CashSessions, _sessions.Where(s => s.Fecha is DateOnly date
            && date.Year == SelectedMonth?.Year && date.Month == SelectedMonth?.Month)
            .OrderByDescending(s => s.Fecha).ThenByDescending(s => s.HoraApertura));
    }

    [RelayCommand]
    public Task LoadSessionSalesAsync() => RunAsync(async () =>
    {
        RequireManager();
        var session = SelectedSession ?? throw new InvalidOperationException("Selecciona una sesión de caja.");
        var sales = await _reporteService.ObtenerVentasSesionAsync(session.SesionCajaID);
        if (SelectedSession?.SesionCajaID != session.SesionCajaID) return;
        ReplaceItems(Sales, sales);
        NotifySummary();
    });

    private void NotifySummary()
    {
        OnPropertyChanged(nameof(InitialFundText));
        OnPropertyChanged(nameof(CashTotalText));
        OnPropertyChanged(nameof(NetCashText));
        OnPropertyChanged(nameof(ExpectedText));
        OnPropertyChanged(nameof(CountedText));
    }

    [RelayCommand]
    public Task ExportCashReportAsync() => RunAsync(async () =>
        ExportReport(await CreateCashReportAsync()));

    [RelayCommand]
    public Task PrintCashReportAsync() => RunAsync(async () =>
        PrintReport(await CreateCashReportAsync()));

    private async Task<TableReportDocument> CreateCashReportAsync()
    {
        RequireManager();
        var session = SelectedSession ?? throw new InvalidOperationException("Selecciona una sesión de caja.");
        var sales = Sales.ToArray();
        var initial = session.MontoInicial ?? 0m;

        return new TableReportDocument(await GetReportIssuerAsync(_configuracionService),
            "Ventas y abonos por turno",
            $"{session.Fecha:dd/MM/yyyy} · {session.HoraApertura:HH:mm} – {(session.HoraCierre.HasValue ? session.HoraCierre.Value.ToString("HH:mm") : "En curso")}",
            [new("Venta / folio", 1.5f), new("Hora", .6f), new("Cliente", 1.4f), new("Producto", 2),
                new("Cantidad", .8f, Numeric: true), new("Precio", 1, Numeric: true),
                new("Total línea", 1, Numeric: true), new("Total factura", 1, Numeric: true), new("Tipo de pago", 1)],
            sales.Select(row => new ReportRow([row.Referencia.TextoParaReporte, row.Fecha?.ToString("HH:mm") ?? "", row.Cliente,
                row.Producto, row.Cantidad?.ToString() ?? "—", row.Precio is decimal precio ? Money(precio) : "—",
                Money(row.Total), row.TotalFactura is decimal total ? Money(total) : "—", row.TipoPago])).ToArray(),
            landscape: true,
            notes: [$"Fondo inicial: {Money(initial)}", $"Efectivo de ventas y abonos: {CashTotalText}",
                $"Efectivo neto del día: {NetCashText}", $"Esperado: {ExpectedText}",
                $"Contado al cierre: {(session.MontoRealContado.HasValue ? Money(session.MontoRealContado.Value) : "Pendiente")}"]);
    }
}
