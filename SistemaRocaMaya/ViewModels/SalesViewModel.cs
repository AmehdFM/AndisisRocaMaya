using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;

namespace SistemaRocaMaya.ViewModels;

/*
Presenta sesiones de caja, ventas asociadas y sus detalles registrados.

Atributos:
- _cajaService: Accede al servicio de caja.
- _ventaService: Accede al servicio de ventas.
- _reporteService: Accede al servicio de reportes.
- _configuracionService: Accede al servicio de configuración.
- _sessionStartDate: Delimita inicio de sesiones consultadas.
- _sessionEndDate: Delimita final de sesiones consultadas.
- _selectedSession: Conserva sesión de caja seleccionada.
- _selectedSale: Conserva la venta actualmente seleccionada.
- CashSessions: Agrupa sesiones del período consultado.
- SelectedCashSales: Agrupa ventas de sesión seleccionada.
- SelectedSaleDetails: Agrupa detalles de venta seleccionada.

Métodos:
- SalesViewModel(): Recibe servicios para consultar ventas.
- LoadAsync(): Carga sesiones del período seleccionado.
- OnSelectedSessionChanged(): Limpia ventas al cambiar sesión.
- OnSelectedSaleChanged(): Limpia detalles al cambiar venta.
- LoadSessionSalesAsync(): Carga ventas de sesión seleccionada.
- LoadSaleDetailsAsync(): Carga detalles de venta seleccionada.
- ExportCashReportAsync(): Exporta ventas de sesión seleccionada.
- PrintCashReportAsync(): Imprime ventas de sesión seleccionada.
- CreateCashReportAsync(): Construye documento de sesión seleccionada.
*/
public partial class SalesViewModel : ViewModelBase
{
    private readonly ICajaService _cajaService;
    private readonly IVentaService _ventaService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    private DateTime _sessionStartDate = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime _sessionEndDate = DateTime.Today;

    [ObservableProperty]
    private SesionCaja? _selectedSession;

    [ObservableProperty]
    private FacturaVenta? _selectedSale;

    public ObservableCollection<SesionCaja> CashSessions { get; } = [];
    public ObservableCollection<FacturaVenta> SelectedCashSales { get; } = [];
    public ObservableCollection<FacturaVentaDetalle> SelectedSaleDetails { get; } = [];

    /* Recibe servicios para consultar ventas. */
    public SalesViewModel(ICajaService cajaService, IVentaService ventaService,
        IReporteService reporteService, IConfiguracionService configuracionService,
        IAutenticacionService authentication) : base(authentication)
    {
        _cajaService = cajaService;
        _ventaService = ventaService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
    }

    /* Carga sesiones del período seleccionado. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        var sessions = await _cajaService.ObtenerSesionesAsync(
            DateOnly.FromDateTime(SessionStartDate), DateOnly.FromDateTime(SessionEndDate));
        ReplaceItems(CashSessions, sessions);
        SelectedSession = null;
    });

    /* Limpia ventas al cambiar sesión. */
    partial void OnSelectedSessionChanged(SesionCaja? value)
    {
        SelectedCashSales.Clear();
        SelectedSale = null;
    }

    /* Limpia detalles al cambiar venta. */
    partial void OnSelectedSaleChanged(FacturaVenta? value) => SelectedSaleDetails.Clear();

    /* Carga ventas de sesión seleccionada. */
    [RelayCommand]
    public Task LoadSessionSalesAsync() => RunAsync(async () =>
    {
        RequireManager();
        var session = SelectedSession ?? throw new InvalidOperationException("Selecciona una sesión de caja.");
        var sales = await _reporteService.ObtenerVentasContadoAsync(session.SesionCajaID);
        if (SelectedSession?.SesionCajaID != session.SesionCajaID) return;
        ReplaceItems(SelectedCashSales, sales);
        SelectedSale = null;
    });

    /* Carga detalles de venta seleccionada. */
    [RelayCommand]
    public Task LoadSaleDetailsAsync() => RunAsync(async () =>
    {
        RequireManager();
        var sale = SelectedSale ?? throw new InvalidOperationException("Selecciona una venta.");
        var details = await _ventaService.ObtenerDetalleAsync(sale.FacturaVentaID);
        if (SelectedSale?.FacturaVentaID != sale.FacturaVentaID) return;
        ReplaceItems(SelectedSaleDetails, details);
    });

    /* Exporta ventas de sesión seleccionada. */
    [RelayCommand]
    public Task ExportCashReportAsync() => RunAsync(async () =>
        ExportReport(await CreateCashReportAsync(), "Ventas_por_turno.pdf"));

    /* Imprime ventas de sesión seleccionada. */
    [RelayCommand]
    public Task PrintCashReportAsync() => RunAsync(async () =>
        PrintReport(await CreateCashReportAsync()));

    /* Construye documento de sesión seleccionada. */
    private async Task<TableReportDocument> CreateCashReportAsync()
    {
        RequireManager();
        var selected = SelectedSession ?? throw new InvalidOperationException("Selecciona una sesión de caja.");
        var sessions = await _cajaService.ObtenerSesionesAsync(
            DateOnly.FromDateTime(SessionStartDate), DateOnly.FromDateTime(SessionEndDate));
        var session = sessions.SingleOrDefault(item => item.SesionCajaID == selected.SesionCajaID)
            ?? throw new InvalidOperationException("La sesión seleccionada no pertenece al período consultado.");
        var sales = await _reporteService.ObtenerVentasContadoAsync(session.SesionCajaID);
        return new TableReportDocument(await GetCompanyNameAsync(_configuracionService),
            "Ventas en efectivo por turno",
            $"{session.SesionCajaCodigo} · {session.Fecha:dd/MM/yyyy} · {session.HoraApertura} – {session.HoraCierre}",
            [new("Factura"), new("Fecha y hora", 2), new("Subtotal", Numeric: true),
                new("Impuesto", Numeric: true), new("Total", Numeric: true)],
            sales.Select(sale => new ReportRow([sale.FacturaVentaCodigo ?? "",
                sale.Fecha?.ToString("dd/MM/yyyy HH:mm") ?? "", Money(sale.Subtotal ?? 0m),
                Money(sale.Impuesto ?? 0m), Money(sale.Total ?? 0m)])).ToArray(),
            notes: [$"Fondo inicial: {Money(session.MontoInicial ?? 0m)}",
                $"Ventas: {Money(session.TotalVentasContado ?? 0m)} · Otros ingresos: {Money(session.TotalOtrosIngresos ?? 0m)} · Egresos: {Money(session.TotalEgresos ?? 0m)}",
                $"Esperado: {Money(session.MontoEsperado ?? 0m)} · Contado: {(session.MontoRealContado.HasValue ? Money(session.MontoRealContado.Value) : "Pendiente")} · Diferencia: {(session.Diferencia.HasValue ? Money(session.Diferencia.Value) : "Pendiente")}"]);
    }
}
