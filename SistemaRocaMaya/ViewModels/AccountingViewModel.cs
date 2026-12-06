using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina consultas contables y presenta reportes financieros para la gerencia.

Atributos:
- _contabilidadService: Accede al servicio de contabilidad.
- _reporteService: Accede al servicio de reportes.
- _configuracionService: Accede al servicio de configuración.
- _selectedSection: Identifica sección contable actualmente seleccionada.
- _startDate: Delimita inicio del período consultado.
- _endDate: Delimita final del período consultado.
- _cutoffDate: Determina fecha del balance consultado.
- _selectedAccount: Conserva la cuenta actualmente seleccionada.
- _incomeStatement: Conserva resultados del período consultado.
- _financialPosition: Conserva situación financiera del corte.
- FinancialPositionAccounts: Selecciona cuentas patrimoniales del balance.
- Sections: Enumera secciones disponibles para navegación.
- LedgerAccounts: Agrupa cuentas disponibles para consultar.
- JournalEntries: Contiene movimientos del diario consultado.
- LedgerEntries: Contiene movimientos del mayor consultado.
- ManagementIndicators: Agrupa indicadores financieros para presentación.
- _indicatorChartPeriod: Describe intervalo mensual del gráfico.

Métodos:
- AccountingViewModel(): Recibe servicios para coordinar contabilidad.
- LoadAsync(): Carga cuentas y sección contable.
- RefreshAsync(): Actualiza consulta contable actualmente seleccionada.
- SelectSection(): Selecciona una sección contable válida.
- ExportAsync(): Exporta reporte contable actualmente seleccionado.
- PrintAsync(): Imprime reporte contable actualmente seleccionado.
- RefreshSectionAsync(): Actualiza datos según sección contable.
- LoadIndicatorsAsync(): Consulta resumen y seis mensualidades.
- CreateReportAsync(): Construye documento contable actualmente seleccionado.
*/
public partial class AccountingViewModel : ViewModelBase
{
    private readonly IContabilidadService _contabilidadService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    private string _selectedSection = "Resumen contable";

    [ObservableProperty]
    private DateTime _startDate = new(DateTime.Today.Year, DateTime.Today.Month, 1);

    [ObservableProperty]
    private DateTime _endDate = DateTime.Today;

    [ObservableProperty]
    private DateTime _cutoffDate = DateTime.Today;

    [ObservableProperty]
    private CuentaContable? _selectedAccount;

    [ObservableProperty]
    private EstadoResultadosReporte? _incomeStatement;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FinancialPositionAccounts))]
    private SituacionFinancieraReporte? _financialPosition;

    public IReadOnlyList<SaldoCuentaReporte> FinancialPositionAccounts => FinancialPosition?.Cuentas
        .Where(account => account.TipoCuenta is TipoCuenta.Activo or TipoCuenta.Pasivo or TipoCuenta.Patrimonio)
        .ToArray() ?? [];

    private (string Section, Func<ReportIssuer, ReportDocument> Build)? _appliedReport;

    public static IReadOnlyList<string> Sections { get; } =
    [
        "Resumen contable", "Libro diario", "Libro mayor",
        "Estado de resultados", "Estado de situación financiera"
    ];

    public ObservableCollection<CuentaContable> LedgerAccounts { get; } = [];
    public ObservableCollection<FilaDiario> JournalEntries { get; } = [];
    public ObservableCollection<FilaMayor> LedgerEntries { get; } = [];
    public ObservableCollection<AccountingIndicatorViewModel> ManagementIndicators { get; } = [];

    [ObservableProperty]
    private string _indicatorChartPeriod = "";

    [ObservableProperty]
    private string _appliedCriteria = "";

    [ObservableProperty]
    private bool _hasPendingFilters;

    partial void OnSelectedSectionChanged(string value)
    {
        _appliedReport = null;
        AppliedCriteria = "";
        HasPendingFilters = false;
    }

    partial void OnStartDateChanged(DateTime value) => InvalidateRange();
    partial void OnEndDateChanged(DateTime value) => InvalidateRange();

    partial void OnCutoffDateChanged(DateTime value)
    {
        if (SelectedSection == "Estado de situación financiera") InvalidateReport();
    }

    partial void OnSelectedAccountChanged(CuentaContable? value)
    {
        if (SelectedSection == "Libro mayor") InvalidateReport();
    }

    private void InvalidateRange()
    {
        if (SelectedSection != "Estado de situación financiera") InvalidateReport();
    }

    private void InvalidateReport()
    {
        _appliedReport = null;
        HasPendingFilters = AppliedCriteria.Length > 0;
    }

    /* Recibe servicios para coordinar contabilidad. */
    public AccountingViewModel(IContabilidadService contabilidadService, IReporteService reporteService,
        IConfiguracionService configuracionService, IAutenticacionService authentication) : base(authentication)
    {
        _contabilidadService = contabilidadService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
    }

    /* Carga cuentas y sección contable. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        var selectedId = SelectedAccount?.CuentaContableID;
        var accounts = await _contabilidadService.ObtenerCuentasAsync();
        ReplaceItems(LedgerAccounts, accounts);
        SelectedAccount = accounts.FirstOrDefault(account => account.CuentaContableID == selectedId)
            ?? accounts.FirstOrDefault();
        await RefreshSectionAsync();
    });

    /* Actualiza consulta contable actualmente seleccionada. */
    [RelayCommand]
    public Task RefreshAsync() => RunAsync(RefreshSectionAsync);

    /* Selecciona una sección contable válida. */
    public void SelectSection(string section)
    {
        if (!Sections.Contains(section)) throw new ArgumentException("Sección contable no válida.");
        SelectedSection = section;
    }

    /* Exporta reporte contable actualmente seleccionado. */
    [RelayCommand]
    public Task ExportAsync() => RunAsync(async () =>
    {
        var section = SelectedSection;
        ExportReport(await CreateReportAsync(section));
    });

    /* Imprime reporte contable actualmente seleccionado. */
    [RelayCommand]
    public Task PrintAsync() => RunAsync(async () =>
        PrintReport(await CreateReportAsync(SelectedSection)));

    /* Actualiza datos según sección contable. */
    private async Task RefreshSectionAsync()
    {
        var section = SelectedSection;
        var (criteria, build) = await QuerySectionAsync(section);
        _appliedReport = (section, build);
        AppliedCriteria = criteria;
        HasPendingFilters = false;
    }

    /* Consulta resumen y seis mensualidades. */
    private async Task LoadIndicatorsAsync(IReadOnlyList<IndicadorFinanciero> summary, DateOnly to)
    {
        var lastMonth = new DateOnly(to.Year, to.Month, 1);
        var firstMonth = lastMonth.AddMonths(-5);
        var series = summary.ToDictionary(indicator => indicator.Nombre, _ => new List<IndicatorMonth>());
        for (var offset = 0; offset < 6; offset++)
        {
            var start = firstMonth.AddMonths(offset);
            var end = offset == 5 ? to : start.AddMonths(1).AddDays(-1);
            var monthly = await _reporteService.ObtenerIndicadoresAsync(start, end);
            foreach (var indicator in monthly)
                series[indicator.Nombre].Add(new(start.ToString("MMM yyyy"), indicator.Valor, indicator.Unidad));
        }

        IndicatorChartPeriod = $"Evolución mensual · {firstMonth:dd/MM/yyyy} – {to:dd/MM/yyyy}. "
            + "El último mes llega hasta la fecha Hasta. El valor superior corresponde al rango Desde–Hasta.";
        ReplaceItems(ManagementIndicators, summary.Select(indicator => new AccountingIndicatorViewModel(
            indicator.Nombre, indicator.Valor, indicator.Unidad, series[indicator.Nombre])));
    }

    /* Construye el documento con el resultado que se mostró para la sección activa. */
    private async Task<ReportDocument> CreateReportAsync(string section)
    {
        RequireManager();
        if (_appliedReport is not { } applied || applied.Section != section)
            await RefreshSectionAsync();
        return _appliedReport!.Value.Build(await GetReportIssuerAsync(_configuracionService));
    }

    private async Task<(string Criteria, Func<ReportIssuer, ReportDocument> Build)> QuerySectionAsync(string section)
    {
        RequireManager();
        var from = DateOnly.FromDateTime(StartDate);
        var to = DateOnly.FromDateTime(EndDate);
        var cutoff = DateOnly.FromDateTime(CutoffDate);
        var account = SelectedAccount;
        var period = $"{from:dd/MM/yyyy} – {to:dd/MM/yyyy}";
        switch (section)
        {
            case "Resumen contable":
                var indicators = await _reporteService.ObtenerIndicadoresAsync(from, to);
                await LoadIndicatorsAsync(indicators, to);
                return (period, issuer => new FinancialIndicatorsDocument(issuer, from, to, indicators));
            case "Libro diario":
                var journal = await _reporteService.ObtenerLibroDiarioAsync(from, to);
                ReplaceItems(JournalEntries, journal);
                return (period, issuer => new TableReportDocument(issuer, "Libro diario", period,
                    [new("Fecha"), new("Asiento"), new("Descripción", 2), new("Cuenta", 2),
                        new("Debe", Numeric: true), new("Haber", Numeric: true)],
                    journal.Select(row => new ReportRow([row.Fecha.ToString("dd/MM/yyyy"), row.Referencia.TextoParaReporte,
                        row.Descripcion, $"{row.CuentaCodigo} · {row.CuentaNombre}", Money(row.Debe), Money(row.Haber)])).ToArray(),
                    landscape: true));
            case "Libro mayor":
                if (account is null) throw new InvalidOperationException("Selecciona una cuenta contable.");
                var accountCriteria = $"{account.CuentaContableCodigo} · {account.Nombre} · {period}";
                var ledger = await _reporteService.ObtenerLibroMayorAsync(account.CuentaContableID, from, to);
                ReplaceItems(LedgerEntries, ledger);
                return (accountCriteria, issuer => new TableReportDocument(issuer, "Libro mayor", accountCriteria,
                    [new("Fecha"), new("Asiento"), new("Descripción", 2), new("Debe", Numeric: true),
                        new("Haber", Numeric: true), new("Saldo", Numeric: true)],
                    ledger.Select(row => new ReportRow([row.Fecha?.ToString("dd/MM/yyyy") ?? "", row.Referencia.TextoParaReporte,
                        row.Descripcion, Money(row.Debe), Money(row.Haber), Money(row.Saldo)])).ToArray(),
                    landscape: true));
            case "Estado de resultados":
                var income = await _reporteService.ObtenerEstadoResultadosAsync(from, to);
                IncomeStatement = income;
                return (period, issuer => CreateIncomeStatement(issuer, period, income));
            case "Estado de situación financiera":
                var position = await _reporteService.ObtenerSituacionFinancieraAsync(cutoff);
                FinancialPosition = position;
                return ($"Corte al {cutoff:dd/MM/yyyy}", issuer => new FinancialPositionDocument(issuer, cutoff, position));
            default:
                throw new InvalidOperationException("Selecciona una sección contable válida.");
        }
    }

    private static TableReportDocument CreateIncomeStatement(ReportIssuer issuer, string period, EstadoResultadosReporte income)
    {
        var rows = income.Cuentas.Select(row => new ReportRow(
            [row.Codigo, row.Nombre, Money(row.TipoCuenta == TipoCuenta.Ingreso
                ? row.Haber - row.Debe : row.Debe - row.Haber)])).ToList();
        rows.Add(new(["", "Total ingresos", Money(income.Ingresos)], IsTotal: true));
        rows.Add(new(["", "Total costos", Money(income.Costos)], IsTotal: true));
        rows.Add(new(["", "Total gastos", Money(income.Gastos)], IsTotal: true));
        rows.Add(new(["", "Utilidad neta", Money(income.UtilidadNeta)], IsTotal: true));
        return new TableReportDocument(issuer, "Estado de resultados", period,
            [new("Código"), new("Cuenta", 2), new("Importe", Numeric: true)], rows);
    }
}
