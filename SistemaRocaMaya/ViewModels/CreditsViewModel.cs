using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;
using SistemaRocaMaya.Views;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina consultas de créditos, cobros autorizados e informes de antigüedad.

Atributos:
- _clienteService: Accede al servicio de clientes.
- _creditoService: Accede al servicio de créditos.
- _reporteService: Accede al servicio de reportes.
- _configuracionService: Accede al servicio de configuración.
- _searchText: Recibe criterio textual de búsqueda.
- _selectedCustomer: Conserva el cliente actualmente seleccionado.
- _selectedCredit: Conserva el crédito actualmente seleccionado.
- _selectedCustomerBalance: Conserva saldo del cliente seleccionado.
- _paymentAmount: Recibe importe solicitado para abono.
- _authorizationCode: Recibe código para autorizar operaciones.
- _canReceivePaymentWithoutAuthorization: Indica permiso para abonar directamente.
- _agingSearchText: Recibe criterio para filtrar clientes.
- _agingAsOfDate: Determina fecha del informe crediticio.
- CustomersWithCredit: Agrupa clientes con créditos registrados.
- AgingPageRows: Contiene el detalle de los clientes de la página actual.
- SelectedCustomerBalanceText: Presenta saldo seleccionado con formato.

Métodos:
- CreditsViewModel(): Recibe servicios para gestionar créditos.
- LoadAsync(): Carga clientes con créditos pendientes.
- OnSelectedCustomerChanged(): Limpia créditos al cambiar cliente.
- OnSelectedCreditChanged(): Limpia abonos al cambiar crédito.
- LoadCustomerCreditsAsync(): Carga créditos del cliente seleccionado.
- RegisterPaymentAsync(): Registra abono verificando autorización necesaria.
- LoadAgingAsync(): Carga saldos clasificados por antigüedad.
- ExportAgingReportAsync(): Exporta antigüedad de saldos consultada.
- PrintAgingReportAsync(): Imprime antigüedad de saldos consultada.
- RefreshCustomersAsync(): Actualiza clientes con créditos pendientes.
- RefreshCreditsAsync(): Actualiza créditos y saldo seleccionado.
- RefreshPaymentsAsync(): Actualiza abonos del crédito seleccionado.
- QueryAgingAsync(): Consulta antigüedad filtrada por cliente.
- CreateAgingReportAsync(): Construye documento de antigüedad crediticia.
*/
public partial class CreditsViewModel : ViewModelBase
{
    private readonly IClienteService _clienteService;
    private readonly ICreditoService _creditoService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    private string _searchText = "";

    private IReadOnlyList<Cliente> _creditCustomers = [];

    [ObservableProperty]
    private Cliente? _selectedCustomer;

    [ObservableProperty]
    private Credito? _selectedCredit;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedCustomerBalanceText))]
    private decimal _selectedCustomerBalance;

    [ObservableProperty]
    private decimal _paymentAmount;

    [ObservableProperty]
    private string _authorizationCode = "";

    [ObservableProperty]
    private bool _canReceivePaymentWithoutAuthorization;

    [ObservableProperty]
    private string _agingSearchText = "";

    [ObservableProperty]
    private DateTime _agingAsOfDate = DateTime.Today;

    [ObservableProperty]
    private string _agingOrder = "Mayor atraso";

    public IReadOnlyList<string> AgingOrders { get; } = ["Mayor atraso", "Mayor saldo"];
    public ObservableCollection<FacturaCreditoCliente> CustomerInvoices { get; } = [];
    public CatalogPager AgingPager { get; } = new(fixedPageSize: 5);
    public ObservableCollection<AgingBar> BalanceBars { get; } = [];
    public ObservableCollection<AgingBar> OverdueBars { get; } = [];

    public ObservableCollection<VentaCreditoSesion> CustomerSessionSales { get; } = [];

    public ObservableCollection<Cliente> CustomersWithCredit { get; } = [];
    private ReportSnapshot<AntiguedadSaldo>? _appliedAging;
    private IReadOnlyList<AntiguedadSaldo>? _agingSource;
    private IReadOnlyList<Cliente> _agingCustomers = [];

    private IReadOnlyList<AntiguedadSaldo> _agingRows = [];
    private AgingCustomerGroup[] _orderedAgingCustomers = [];
    private decimal _agingMaxBalance = 1m;
    private int _agingMaxDays = 1;

    public ObservableCollection<AntiguedadSaldo> AgingPageRows { get; } = [];
    public string SelectedCustomerBalanceText => Money(SelectedCustomerBalance);

    /* Recibe servicios para gestionar créditos. */
    public CreditsViewModel(IClienteService clienteService, ICreditoService creditoService,
        IReporteService reporteService, IConfiguracionService configuracionService,
        IAutenticacionService authentication) : base(authentication)
    {
        _clienteService = clienteService;
        _creditoService = creditoService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
        AgingPager.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(CatalogPager.Items)) RefreshAgingPage();
        };
    }

    /* Carga clientes con créditos pendientes. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(RefreshCustomersAsync);

    partial void OnSearchTextChanged(string value) => ApplyCustomerFilter();

    /* Limpia créditos al cambiar cliente. */
    partial void OnSelectedCustomerChanged(Cliente? value)
    {
        CustomerInvoices.Clear();
        CustomerSessionSales.Clear();
        SelectedCustomerBalance = 0m;
        SelectedCredit = null;
    }

    /* Carga créditos del cliente seleccionado. */
    [RelayCommand]
    public Task LoadCustomerCreditsAsync() => RunAsync(async () =>
    {
        var customer = SelectedCustomer ?? throw new InvalidOperationException("Selecciona un cliente.");
        await RefreshCreditsAsync(customer.ClienteID);
    });

    /* Registra abono verificando autorización necesaria. */
    [RelayCommand]
    public Task RegisterPaymentAsync() => RunAsync(async () =>
    {
        var credit = SelectedCredit ?? throw new InvalidOperationException("Selecciona el crédito que recibirá el abono.");
        if (credit.ClienteID != SelectedCustomer?.ClienteID)
            throw new InvalidOperationException("El crédito no pertenece al cliente seleccionado.");
        var code = AuthorizationCode;
        AuthorizationCode = "";
        if (!IsManager)
        {
            if (!Authentication.EsModoEmpleado) throw new InvalidOperationException("Inicia sesión para registrar abonos.");
            var configuration = await _configuracionService.ObtenerAsync();
            if (configuration?.PermitirEmpleadoCobrarCredito != true
                && !await Authentication.ValidarCodigoAutorizacionAsync(code))
                throw new InvalidOperationException("El abono requiere autorización de gerencia.");
        }
        await _creditoService.RegistrarAbonoAsync(credit.CreditoID, PaymentAmount, requiereCajaAbierta: !IsManager, soloSesionActual: !IsManager);
        _agingSource = null;
        _appliedAging = null;
        PaymentAmount = 0m;
        await RefreshCreditsAsync(credit.ClienteID!.Value);
        StatusMessage = "Abono registrado.";
    });

    /* Carga saldos clasificados por antigüedad. */
    [RelayCommand]
    public Task LoadAgingAsync() => RunAsync(RefreshAgingAsync);

    private async Task RefreshAgingAsync()
    {
        RequireManager();
        CancelPendingFilterRefresh();
        var cutoff = DateOnly.FromDateTime(AgingAsOfDate);
        _agingSource = await _reporteService.ObtenerAntiguedadSaldosAsync(cutoff);
        _agingCustomers = await _clienteService.ObtenerTodosAsync();
        ApplyAgingFilter();
    }

    private void ApplyAgingFilter()
    {
        if (_agingSource is null) return;
        var cutoff = DateOnly.FromDateTime(AgingAsOfDate);
        var search = AgingSearchText.Trim();
        var criteria = $"Saldos al {cutoff:dd/MM/yyyy}";
        if (search.Length > 0)
        {
            criteria += $" · Cliente: {search}";
            var ids = _agingCustomers.Where(customer => ClienteService.CoincideConBusqueda(customer, search))
                .Select(customer => customer.ClienteID).ToHashSet();
            _agingRows = _agingSource.Where(row => ids.Contains(row.ClienteID)).ToArray();
        }
        else
        {
            _agingRows = _agingSource;
        }
        _appliedAging = new(criteria, _agingRows);
        ApplyAgingOrder();
    }

    partial void OnAgingSearchTextChanged(string value) => ApplyAgingFilter();

    partial void OnAgingAsOfDateChanged(DateTime value)
    {
        _agingSource = null;
        _appliedAging = null;
        ScheduleFilterRefresh(LoadAgingAsync);
    }

    partial void OnAgingOrderChanged(string value) => ApplyAgingOrder();

    private void ApplyAgingOrder()
    {
        var customers = _agingRows.GroupBy(row => new { row.ClienteID, row.ClienteNombre })
            .Select(group => new AgingCustomerGroup(group.Key.ClienteID, group.Key.ClienteNombre,
                group.Sum(row => row.Saldo), group.Max(row => row.DiasMora), group.ToArray())).ToArray();

        var ordered = AgingOrder == "Mayor saldo"
            ? customers.OrderByDescending(customer => customer.Balance).ThenByDescending(customer => customer.Days)
            : customers.OrderByDescending(customer => customer.Days).ThenByDescending(customer => customer.Balance);

        _agingMaxBalance = Math.Max(1m, customers.Select(customer => customer.Balance).DefaultIfEmpty().Max());
        _agingMaxDays = Math.Max(1, customers.Select(customer => customer.Days).DefaultIfEmpty().Max());
        _orderedAgingCustomers = ordered.ThenBy(customer => customer.Name).ThenBy(customer => customer.Id).ToArray();
        AgingPager.SetItems(_orderedAgingCustomers, "No hay saldos para los filtros consultados.");
    }

    private void RefreshAgingPage()
    {
        var visible = AgingPager.Items.Cast<AgingCustomerGroup>().ToArray();
        ReplaceItems(AgingPageRows, visible.SelectMany(customer => customer.Rows));
        ReplaceItems(BalanceBars, visible.Select(customer => new AgingBar(customer.Name,
            $"L {customer.Balance:N2}", (double)(customer.Balance / _agingMaxBalance),
            customer.Balance <= 500m ? "Bajo" : customer.Balance <= 1000m ? "Medio" : "Alto")));
        ReplaceItems(OverdueBars, visible.Select(customer => new AgingBar(customer.Name,
            $"{customer.Days} días", (double)customer.Days / _agingMaxDays,
            customer.Days <= 15 ? "Bajo" : customer.Days <= 30 ? "Medio" : "Alto")));
    }

    public Task OpenAgingCustomerAsync(int customerId) => RunAsync(async () =>
    {
        RequireManager();
        var customer = CustomersWithCredit.FirstOrDefault(item => item.ClienteID == customerId);
        if (customer is null)
        {
            SearchText = "";
            await RefreshCustomersAsync();
            customer = CustomersWithCredit.FirstOrDefault(item => item.ClienteID == customerId);
        }
        if (customer is null)
        {
            customer = await _clienteService.ObtenerPorIdAsync(customerId)
                ?? throw new InvalidOperationException("No se encontró el cliente.");
            CustomersWithCredit.Add(customer);
        }

        SelectedCustomer = customer;
        await RefreshCreditsAsync(customerId);
    });

    /* Exporta antigüedad de saldos consultada. */
    [RelayCommand]
    public Task ExportAgingReportAsync() => RunAsync(async () =>
        ExportReport(await CreateAgingReportAsync()));

    /* Imprime antigüedad de saldos consultada. */
    [RelayCommand]
    public Task PrintAgingReportAsync() => RunAsync(async () =>
        PrintReport(await CreateAgingReportAsync()));

    /* Actualiza clientes con créditos pendientes. */
    private async Task RefreshCustomersAsync()
    {
        var configuration = await _configuracionService.ObtenerAsync();
        CanReceivePaymentWithoutAuthorization = IsManager
            || Authentication.EsModoEmpleado && configuration?.PermitirEmpleadoCobrarCredito == true;
        var customers = await _clienteService.ObtenerTodosAsync();
        var customerIds = IsManager
            ? (await _creditoService.ObtenerPendientesAsync()).Select(credit => credit.ClienteID).ToHashSet()
            : (await _creditoService.ObtenerVentasSesionActualAsync()).Select(sale => sale.Credito.ClienteID).ToHashSet();
        _creditCustomers = customers.Where(customer => customerIds.Contains(customer.ClienteID)).ToArray();
        ApplyCustomerFilter();
    }

    private void ApplyCustomerFilter()
    {
        var search = SearchText.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        ReplaceItems(CustomersWithCredit, _creditCustomers.Where(customer => ClienteService.CoincideConBusqueda(customer, search))
            .OrderByDescending(customer => customer.ClienteID == id));
        SelectedCustomer = null;
    }

    /* Actualiza créditos y saldo seleccionado. */
    private async Task RefreshCreditsAsync(int customerId)
    {
        if (!IsManager)
        {
            var sessionSales = await _creditoService.ObtenerVentasSesionActualAsync();
            if (SelectedCustomer?.ClienteID == customerId)
                ReplaceItems(CustomerSessionSales, sessionSales.Where(sale => sale.Credito.ClienteID == customerId));
            return;
        }

        var invoices = await _creditoService.ObtenerFacturasClienteAsync(customerId);
        if (SelectedCustomer?.ClienteID != customerId) return;
        ReplaceItems(CustomerInvoices, invoices);
        SelectedCustomerBalance = invoices.Sum(invoice => invoice.Saldo);
        SelectedCredit = null;
    }

    /* Construye documento de antigüedad crediticia. */
    private async Task<TableReportDocument> CreateAgingReportAsync()
    {
        RequireManager();
        if (_appliedAging is null) await RefreshAgingAsync();
        var snapshot = _appliedAging!;
        var rows = _orderedAgingCustomers.SelectMany(customer => customer.Rows).ToArray();
        return new TableReportDocument(await GetReportIssuerAsync(_configuracionService),
            "Antigüedad de cuentas por cobrar", snapshot.Criteria,
            [new("Cliente", 2), new("Vencimiento"), new("Saldo", Numeric: true), new("Días mora", Numeric: true),
                new("Vigente", Numeric: true), new("1–30 días", Numeric: true), new("31–60 días", Numeric: true),
                new("61–90 días", Numeric: true), new("Más de 90", Numeric: true)],
            rows.Select(row => new ReportRow([row.ClienteNombre, row.FechaVencimiento?.ToString("dd/MM/yyyy") ?? "Sin vencimiento",
                Money(row.Saldo), row.DiasMora.ToString(), Money(row.Vigente), Money(row.Mora1A30),
                Money(row.Mora31A60), Money(row.Mora61A90), Money(row.MoraMayor90)])).ToArray(),
            landscape: true, notes: [$"Saldo total: {Money(rows.Sum(row => row.Saldo))}"]);
    }
}

internal sealed record AgingCustomerGroup(int Id, string Name, decimal Balance, int Days,
    IReadOnlyList<AntiguedadSaldo> Rows);

public sealed record AgingBar(string Name, string Value, double Fraction, string Level)
{
    public double Height => Math.Max(0, Fraction) * 110;
}
