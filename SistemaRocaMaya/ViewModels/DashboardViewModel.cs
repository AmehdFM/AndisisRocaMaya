using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Presenta ventas, caja, créditos e inventario como resumen operativo diario.

Atributos:
- _ventaService: Accede al servicio de ventas.
- _cajaService: Accede al servicio de caja.
- _creditoService: Accede al servicio de créditos.
- _inventarioService: Accede al servicio de inventario.
- _salesTodayText: Presenta ventas diarias con formato.
- _salesTodayCount: Conserva cantidad de ventas diarias.
- _cashStateText: Describe estado de caja actual.
- _receivablesText: Presenta cuentas por cobrar formateadas.
- _inventoryValueText: Presenta valor del inventario formateado.
- RecentSales: Agrupa ventas recientes del día.

Métodos:
- DashboardViewModel(): Recibe servicios para consultar indicadores.
- LoadAsync(): Actualiza resumen operativo del día.
*/
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IVentaService _ventaService;
    private readonly ICajaService _cajaService;
    private readonly ICreditoService _creditoService;
    private readonly IInventarioService _inventarioService;

    [ObservableProperty]
    private string _salesTodayText = "";

    [ObservableProperty]
    private int _salesTodayCount;

    [ObservableProperty]
    private string _cashStateText = "";

    [ObservableProperty]
    private string _receivablesText = "";

    [ObservableProperty]
    private string _inventoryValueText = "";

    public ObservableCollection<FacturaVenta> RecentSales { get; } = [];

    /* Recibe servicios para consultar indicadores. */
    public DashboardViewModel(IVentaService ventaService, ICajaService cajaService,
        ICreditoService creditoService, IInventarioService inventarioService,
        IAutenticacionService authentication) : base(authentication)
    {
        _ventaService = ventaService;
        _cajaService = cajaService;
        _creditoService = creditoService;
        _inventarioService = inventarioService;
    }

    /* Actualiza resumen operativo del día. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var sales = await _ventaService.ObtenerPorPeriodoAsync(today, today);
        var cash = await _cajaService.ObtenerSesionAbiertaAsync();
        var credits = await _creditoService.ObtenerPendientesAsync();
        var inventory = await _inventarioService.ObtenerValorInventarioAsync();
        SalesTodayText = Money(sales.Sum(sale => sale.Total ?? 0m));
        SalesTodayCount = sales.Count;
        CashStateText = cash is null ? "Caja cerrada" : $"Caja abierta · Esperado: {Money(cash.MontoEsperado ?? 0m)}";
        ReceivablesText = Money(credits.Sum(credit => (credit.SaldoCapital ?? 0m) + (credit.SaldoInteres ?? 0m)));
        InventoryValueText = Money(inventory);
        ReplaceItems(RecentSales, sales.OrderByDescending(sale => sale.Fecha).Take(5));
    });
}
