using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

public partial class AccountingViewModel : ViewModelBase
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-HN");
    private readonly IContabilidadService _contabilidadService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;
    private IReadOnlyList<FilaDiario> _journal = [];
    private Func<ReportIssuer, ReportDocument>? _buildReport;
    private DateOnly? _ledgerAccountsCutoff;

    [ObservableProperty] private string _selectedSection = "Resumen contable";
    [ObservableProperty] private DateTime _startDate = DateTime.Today;
    [ObservableProperty] private DateTime _endDate = DateTime.Today;
    [ObservableProperty] private int _selectedYear = DateTime.Today.Year;
    [ObservableProperty] private int _selectedMonth = DateTime.Today.Month;
    [ObservableProperty] private DateOnly? _selectedJournalDay;
    [ObservableProperty] private CuentaContable? _selectedAccount;
    [ObservableProperty] private AccountingIndicatorViewModel? _selectedIndicator;
    [ObservableProperty] private string _appliedCriteria = "";
    [ObservableProperty] private decimal _ledgerDebits;
    [ObservableProperty] private decimal _ledgerCredits;
    [ObservableProperty] private decimal _ledgerBalance;
    [ObservableProperty] private EstadoResultadosReporte? _incomeStatement;
    [ObservableProperty] private ReportChart? _incomeChart;
    [ObservableProperty] private ReportChart? _positionChart;
    [ObservableProperty] private string _positionEquation = "";

    public static IReadOnlyList<string> Sections { get; } =
        ["Resumen contable", "Libro diario", "Libro mayor", "Estado de resultados", "Estado de situación financiera"];

    public IReadOnlyList<CalendarMonth> Months { get; } = Enumerable.Range(1, 12)
        .Select(month => new CalendarMonth(month, Spanish.DateTimeFormat.GetMonthName(month))).ToArray();

    public ObservableCollection<int> Years { get; } = [DateTime.Today.Year];
    public ObservableCollection<CuentaContable> LedgerAccounts { get; } = [];
    public ObservableCollection<DateOnly> JournalDays { get; } = [];
    public ObservableCollection<AccountingJournalEntry> JournalEntries { get; } = [];
    public ObservableCollection<FilaMayor> LedgerEntries { get; } = [];
    public ObservableCollection<AccountingIndicatorViewModel> ManagementIndicators { get; } = [];
    public ObservableCollection<AccountingReportLine> IncomeLines { get; } = [];
    public ObservableCollection<AccountingReportLine> AssetLines { get; } = [];
    public ObservableCollection<AccountingReportLine> LiabilityLines { get; } = [];

    public AccountingViewModel(IContabilidadService contabilidadService, IReporteService reporteService,
        IConfiguracionService configuracionService, IAutenticacionService authentication) : base(authentication)
    {
        _contabilidadService = contabilidadService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
    }

    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        var firstDate = await _reporteService.ObtenerPrimeraFechaContableAsync();
        var currentYear = DateTime.Today.Year;
        var selectedYear = SelectedYear >= 1 && SelectedYear <= currentYear ? SelectedYear : currentYear;
        var minimumYear = Math.Min(selectedYear, firstDate?.Year ?? currentYear);
        ReplaceItems(Years, Enumerable.Range(minimumYear, currentYear - minimumYear + 1).Reverse());
        if (SelectedYear == selectedYear)
            OnPropertyChanged(nameof(SelectedYear));
        else
            SelectedYear = selectedYear;
        _ledgerAccountsCutoff = null;
        await RefreshSectionAsync();
    });

    private Task RefreshAsync() => RunAsync(RefreshSectionAsync);

    public void SelectSection(string section)
    {
        if (!Sections.Contains(section)) throw new ArgumentException("Sección contable no válida.");
        SelectedSection = section;
    }

    partial void OnSelectedSectionChanged(string value)
    {
        CancelPendingFilterRefresh();
        _buildReport = null;
        AppliedCriteria = "";
    }

    partial void OnStartDateChanged(DateTime value) => InvalidateReport();
    partial void OnEndDateChanged(DateTime value) => InvalidateReport();
    partial void OnSelectedMonthChanged(int value) => InvalidateReport();
    partial void OnSelectedYearChanged(int value) => InvalidateReport();
    partial void OnSelectedAccountChanged(CuentaContable? value) => InvalidateReport();
    partial void OnSelectedJournalDayChanged(DateOnly? value) => DisplayJournalDay();

    private void InvalidateReport()
    {
        _buildReport = null;
        if (!IsBusy) ScheduleFilterRefresh(RefreshAsync);
    }

    [RelayCommand]
    public Task ExportAsync() => RunAsync(async () => ExportReport(await CreateReportAsync()));

    [RelayCommand]
    public Task PrintAsync() => RunAsync(async () => PrintReport(await CreateReportAsync()));

    private async Task<ReportDocument> CreateReportAsync()
    {
        RequireManager();
        CancelPendingFilterRefresh();
        if (_buildReport is null) await RefreshSectionAsync();
        var buildReport = _buildReport ?? throw new InvalidOperationException(StatusMessage);
        return buildReport(await GetReportIssuerAsync(_configuracionService));
    }

    private async Task RefreshSectionAsync()
    {
        RequireManager();
        var month = new DateOnly(SelectedYear, SelectedMonth, 1);
        var lastDay = new DateOnly(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
        var period = $"{month:dd/MM/yyyy} – {lastDay:dd/MM/yyyy}";
        switch (SelectedSection)
        {
            case "Resumen contable":
                await LoadIndicatorsAsync();
                break;
            case "Libro diario":
                await LoadJournalAsync(month, lastDay);
                break;
            case "Libro mayor":
                await RefreshLedgerAccountsAsync(lastDay);
                await LoadLedgerAsync(month, lastDay, period);
                break;
            case "Estado de resultados":
                await LoadIncomeAsync(month, lastDay, period);
                break;
            case "Estado de situación financiera":
                await LoadPositionAsync(lastDay);
                break;
        }
    }

    private async Task LoadIndicatorsAsync()
    {
        var selectedName = SelectedIndicator?.Nombre;
        var from = DateOnly.FromDateTime(StartDate);
        var to = DateOnly.FromDateTime(EndDate);
        var current = await _reporteService.ObtenerIndicadoresAsync(from, to);
        var month = new DateOnly(to.Year, to.Month, 1);
        var count = Math.Min(6, (month.Year - 1) * 12 + month.Month - 1);
        var history = new List<(DateOnly Month, IReadOnlyList<IndicadorFinanciero> Values)>();
        for (var offset = count; offset > 0; offset--)
        {
            var previous = month.AddMonths(-offset);
            history.Add((previous, await _reporteService.ObtenerIndicadoresMesAsync(previous)));
        }
        ReplaceItems(ManagementIndicators, current.Select(indicator => new AccountingIndicatorViewModel(
            indicator.Nombre, indicator.Valor, indicator.Unidad, history.Select(point => new IndicatorMonth(
                point.Month.ToString("MMM yy", Spanish),
                point.Values.FirstOrDefault(value => value.Nombre == indicator.Nombre)?.Valor))
                .Append(new IndicatorMonth("Consulta", indicator.Valor)).ToArray())));
        SelectedIndicator = ManagementIndicators.FirstOrDefault(indicator => indicator.Nombre == selectedName)
            ?? ManagementIndicators.FirstOrDefault();
        AppliedCriteria = $"{from:dd/MM/yyyy} – {to:dd/MM/yyyy}";
        _buildReport = issuer => new FinancialIndicatorsDocument(issuer, from, to, current);
    }

    private async Task LoadJournalAsync(DateOnly month, DateOnly lastDay)
    {
        _journal = await _reporteService.ObtenerLibroDiarioAsync(month, lastDay);
        var selected = SelectedJournalDay;
        ReplaceItems(JournalDays, _journal.Select(row => DateOnly.FromDateTime(row.Fecha)).Distinct().Order());
        var today = DateOnly.FromDateTime(DateTime.Today);
        SelectedJournalDay = selected.HasValue && JournalDays.Contains(selected.Value) ? selected
            : JournalDays.Contains(today) ? today : JournalDays.Count > 0 ? JournalDays[0] : null;
        DisplayJournalDay();
        _buildReport = CreateJournalReport;
    }

    private void DisplayJournalDay()
    {
        if (SelectedJournalDay is not DateOnly day)
        {
            JournalEntries.Clear();
            AppliedCriteria = "";
            return;
        }
        AppliedCriteria = day.ToString("dd/MM/yyyy");
        ReplaceItems(JournalEntries, _journal.Where(row => DateOnly.FromDateTime(row.Fecha) == day)
            .GroupBy(row => new { row.Fecha, row.AsientoContableID })
            .Select(group =>
            {
                var first = group.First();
                return new AccountingJournalEntry(first.Fecha, first.Referencia, first.Descripcion, first.FolioFactura, group.ToArray());
            }));
    }

    private TableReportDocument CreateJournalReport(ReportIssuer issuer) =>
        new(issuer, "Libro diario", AppliedCriteria,
            [new("Hora"), new("Asiento"), new("Factura", 2), new("Cuenta", 2), new("Concepto", 2),
                new("Abonado", Numeric: true), new("Acreditado", Numeric: true)],
            JournalEntries.SelectMany(entry => entry.Lines.Select((line, index) => new ReportRow(
                [index == 0 ? entry.Date.ToString("HH:mm") : "", index == 0 ? entry.Reference.TextoParaReporte : "",
                    index == 0 ? entry.Invoice ?? "" : "", line.Haber != 0m ? $"    {line.CuentaNombre}" : line.CuentaNombre,
                    index == 0 ? entry.Concept : "", line.Debe == 0m ? "" : Money(line.Debe),
                    line.Haber == 0m ? "" : Money(line.Haber)]))).ToArray(), landscape: true);

    private async Task RefreshLedgerAccountsAsync(DateOnly cutoff)
    {
        if (_ledgerAccountsCutoff == cutoff) return;
        var selectedId = SelectedAccount?.CuentaContableID;
        var accounts = await _contabilidadService.ObtenerCuentasConMovimientosAsync(cutoff);
        ReplaceItems(LedgerAccounts, accounts);
        SelectedAccount = accounts.FirstOrDefault(account => account.CuentaContableID == selectedId) ?? accounts.FirstOrDefault();
        _ledgerAccountsCutoff = cutoff;
    }

    private async Task LoadLedgerAsync(DateOnly month, DateOnly lastDay, string period)
    {
        if (SelectedAccount is not { } account)
        {
            LedgerEntries.Clear();
            LedgerDebits = LedgerCredits = LedgerBalance = 0m;
            AppliedCriteria = period;
            StatusMessage = LedgerAccounts.Count == 0 ? "No hay cuentas con movimientos al cierre del período."
                : "Seleccione una cuenta contable.";
            return;
        }
        var ledger = await _reporteService.ObtenerLibroMayorAsync(account.CuentaContableID, month, lastDay);
        LedgerDebits = ledger.Sum(row => row.Debe);
        LedgerCredits = ledger.Sum(row => row.Haber);
        LedgerBalance = ledger.LastOrDefault()?.Saldo ?? 0m;
        ReplaceItems(LedgerEntries, ledger);
        var criteria = $"{account.Nombre} · {account.CuentaContableCodigo} · {period}";
        AppliedCriteria = criteria;
        _buildReport = issuer => new TableReportDocument(issuer, "Libro mayor", criteria,
            [new("Fecha"), new("Asiento"), new("Concepto", 2), new("Abonado", Numeric: true), new("Acreditado", Numeric: true)],
            ledger.Select(row => new ReportRow([row.Fecha?.ToString("dd/MM/yyyy") ?? "", row.Referencia.TextoParaReporte,
                row.Fecha.HasValue ? row.Descripcion : $"Saldo inicial · {Money(row.Saldo)}", Money(row.Debe), Money(row.Haber)]))
                .Append(new ReportRow(["", "", "Totales del mes", Money(LedgerDebits), Money(LedgerCredits)], IsTotal: true)).ToArray(),
            landscape: true, notes: [$"Saldo al cierre: {Money(LedgerBalance)}"]);
    }

    private async Task LoadIncomeAsync(DateOnly month, DateOnly lastDay, string period)
    {
        var income = await _reporteService.ObtenerEstadoResultadosAsync(month, lastDay);
        var count = Math.Min(6, (month.Year - 1) * 12 + month.Month - 1);
        var history = new List<(DateOnly Month, EstadoResultadosReporte Report)>();
        for (var offset = count; offset > 0; offset--)
        {
            var previous = month.AddMonths(-offset);
            history.Add((previous, await _reporteService.ObtenerEstadoResultadosAsync(previous, previous.AddMonths(1).AddDays(-1))));
        }
        history.Add((month, income));
        var chart = new ReportChart("Ingresos, gastos y utilidad neta",
            history.Select(item => item.Month.ToString("MMM yy", Spanish)).ToArray(),
            [new("Ingresos", history.Select(item => item.Report.Ingresos).ToArray()),
                new("Gastos", history.Select(item => item.Report.Gastos).ToArray()),
                new("Utilidad neta", history.Select(item => item.Report.UtilidadNeta).ToArray())]);
        var lines = AccountingReportPresentation.Income(income);
        IncomeStatement = income;
        IncomeChart = chart;
        ReplaceItems(IncomeLines, lines);
        AppliedCriteria = period;
        _buildReport = issuer => new TableReportDocument(issuer, "Estado de resultados", period,
            [new("Concepto", 3), new("Saldo", Numeric: true)], ToReportRows(lines),
            notes: [$"Ingresos: {Money(income.Ingresos)}", $"Gastos: {Money(income.Gastos)}",
                $"Utilidad neta: {Money(income.UtilidadNeta)}"], chart: chart);
    }

    private async Task LoadPositionAsync(DateOnly cutoff)
    {
        var position = await _reporteService.ObtenerSituacionFinancieraAsync(cutoff);
        var (assets, liabilities) = AccountingReportPresentation.Position(position);
        var chart = new ReportChart("Activos, pasivos y patrimonio",
            ["Total activos", "Total pasivos", "Total patrimonio"],
            [new("Saldo", [position.Activos, position.Pasivos, position.Patrimonio])]);
        var relation = position.Diferencia == 0m ? "=" : "≠";
        var equation = $"{Money(position.Activos)} {relation} {Money(position.Pasivos)} + {Money(position.Patrimonio)}";
        ReplaceItems(AssetLines, assets);
        ReplaceItems(LiabilityLines, liabilities);
        PositionChart = chart;
        PositionEquation = equation;
        var criteria = $"Corte al {cutoff:dd/MM/yyyy}";
        AppliedCriteria = criteria;
        _buildReport = issuer => new TableReportDocument(issuer, "Estado de situación financiera", criteria,
            [new("Cuenta", 3), new("Saldo", Numeric: true)], ToReportRows(assets.Concat(liabilities)),
            notes: [$"Activos = Pasivos + Patrimonio · {equation}"], chart: chart);
    }

    private static ReportRow[] ToReportRows(IEnumerable<AccountingReportLine> lines) =>
        lines.Select(line => new ReportRow(
            [$"{new string(' ', line.Level * 2)}{line.Concept}", line.Amount is decimal amount ? Money(amount) : ""],
            IsTotal: line.Level < 2)).ToArray();
}

public sealed record CalendarMonth(int Number, string Name);
