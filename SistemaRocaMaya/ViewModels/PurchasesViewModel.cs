using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina compras, detalles e informes históricos para gestionar proveedores comerciales.

Atributos:
- _compraService: Accede al servicio de compras.
- _productoService: Accede al servicio de productos.
- _proveedorService: Accede al servicio de proveedores.
- _reporteService: Accede al servicio de reportes.
- _configuracionService: Accede al servicio de configuración.
- _selectedSupplier: Conserva el proveedor actualmente seleccionado.
- _selectedProduct: Conserva el producto actualmente seleccionado.
- _selectedReportSupplier: Conserva proveedor del reporte solicitado.
- _selectedPaymentMethod: Conserva forma de pago seleccionada.
- _quantity: Recibe cantidad de producto solicitada.
- _unitCost: Recibe costo unitario del detalle.
- _reportProductSearchText: Recibe filtro textual del reporte.
- _reportStartDate: Delimita inicio del reporte solicitado.
- _reportEndDate: Delimita final del reporte solicitado.
- Suppliers: Agrupa proveedores disponibles para selección.
- Products: Agrupa productos disponibles para selección.
- ProductRows: Agrupa detalles de compra pendientes.
- Purchases: Contiene compras del período consultado.
- PurchaseCostRows: Contiene historial comparativo por proveedor.
- PaymentMethods: Ofrece formas de pago disponibles.
- PurchaseTotalText: Presenta total de compra formateado.

Métodos:
- PurchasesViewModel(): Recibe servicios para registrar compras.
- LoadAsync(): Carga catálogos y compras registradas.
- AddProduct(): Agrega producto al detalle pendiente.
- RemoveProduct(): Retira detalle de compra pendiente.
- RegisterPurchaseAsync(): Registra compra y actualiza consultas.
- ExportPurchaseReportAsync(): Exporta historial de compras seleccionado.
- PrintPurchaseReportAsync(): Imprime historial de compras seleccionado.
- RefreshPurchasesAsync(): Actualiza compras del período consultado.
- QueryPurchaseReportAsync(): Consulta compras filtradas por producto.
- CreatePurchaseReportAsync(): Construye documento histórico del proveedor.
*/
public partial class PurchasesViewModel : ViewModelBase
{
    private readonly ICompraService _compraService;
    private readonly IProductoService _productoService;
    private readonly IProveedorService _proveedorService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSupplier))]
    private Proveedor? _selectedSupplier;

    [ObservableProperty]
    private Producto? _selectedProduct;

    [ObservableProperty]
    private Proveedor? _selectedReportSupplier;

    [ObservableProperty]
    private TipoPago _selectedPaymentMethod = TipoPago.Contado;

    [ObservableProperty]
    private int _quantity = 1;

    [ObservableProperty]
    private decimal _unitCost;

    [ObservableProperty]
    private decimal? _salePrice;

    [ObservableProperty]
    private string _reportProductSearchText = "";

    [ObservableProperty]
    private DateTime _reportStartDate = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime _reportEndDate = DateTime.Today;

    private IReadOnlyList<Producto> _catalog = [];

    public ObservableCollection<Proveedor> Suppliers { get; } = [];
    public ObservableCollection<Producto> Products { get; } = [];
    public ObservableCollection<PurchaseEntryViewModel> ProductRows { get; } = [];
    public ObservableCollection<CompraReciente> Purchases { get; } = [];
    private ReportSnapshot<HistorialCompraProveedor>? _appliedPurchaseReport;
    private IReadOnlyList<HistorialCompraProveedor>? _purchaseReportSource;

    public ObservableCollection<HistorialCompraProveedor> PurchaseCostRows { get; } = [];
    public IReadOnlyList<TipoPago> PaymentMethods { get; } = Enum.GetValues<TipoPago>();
    public bool HasSupplier => SelectedSupplier is not null;
    public bool CanChangeSupplier => ProductRows.Count == 0;
    public string PurchaseTotalText => Money(ProductRows.Sum(row => row.LineTotal));

    /* Recibe servicios para registrar compras. */
    public PurchasesViewModel(ICompraService compraService, IProductoService productoService,
        IProveedorService proveedorService, IReporteService reporteService,
        IConfiguracionService configuracionService, IAutenticacionService authentication) : base(authentication)
    {
        _compraService = compraService;
        _productoService = productoService;
        _proveedorService = proveedorService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
        ProductRows.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CanChangeSupplier));
            OnPropertyChanged(nameof(PurchaseTotalText));
        };
    }

    /* Carga catálogos y compras registradas. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        await RefreshSuppliersAsync();
        await RefreshProductsAsync();
        await RefreshPurchasesAsync();
    });

    public Task ReloadSuppliersAsync() => RunAsync(async () =>
    {
        RequireManager();
        await RefreshSuppliersAsync();
    });

    private async Task RefreshSuppliersAsync()
    {
        var supplierId = SelectedSupplier?.ProveedorID;
        var reportSupplierId = SelectedReportSupplier?.ProveedorID;
        ReplaceItems(Suppliers, await _proveedorService.ObtenerTodosAsync());
        SelectedSupplier = Suppliers.FirstOrDefault(item => item.ProveedorID == supplierId);
        SelectedReportSupplier = Suppliers.FirstOrDefault(item => item.ProveedorID == reportSupplierId);
    }

    partial void OnSelectedSupplierChanged(Proveedor? value) => FilterProducts();

    partial void OnSelectedReportSupplierChanged(Proveedor? value) => OnHistoryCriteriaChanged();
    partial void OnReportStartDateChanged(DateTime value) => OnHistoryCriteriaChanged();
    partial void OnReportEndDateChanged(DateTime value) => OnHistoryCriteriaChanged();
    partial void OnReportProductSearchTextChanged(string value) => ApplyReportFilter();

    private void OnHistoryCriteriaChanged()
    {
        _purchaseReportSource = null;
        _appliedPurchaseReport = null;
        PurchaseCostRows.Clear();
        if (!IsBusy) ScheduleFilterRefresh(RefreshHistoryAsync);
    }

    private Task RefreshHistoryAsync() => RunAsync(async () =>
    {
        RequireManager();
        await RefreshPurchasesAsync();
        if (SelectedReportSupplier is not null) await ApplyReportAsync();
    });

    internal Task LoadHistoryIfNeededAsync() => SelectedReportSupplier is not null && _purchaseReportSource is null
        ? RefreshHistoryAsync()
        : Task.CompletedTask;

    partial void OnSelectedProductChanged(Producto? value)
    {
        UnitCost = value?.Costo ?? 0m;
        SalePrice = value is null ? null :
            ProductRows.LastOrDefault(row => row.Product.ProductoID == value.ProductoID)?.SalePrice ?? value.PrecioVenta;
    }

    public Task SelectNewProductAsync(int productId) => RunAsync(async () =>
    {
        RequireManager();
        await RefreshProductsAsync();
        SelectedProduct = Products.FirstOrDefault(item => item.ProductoID == productId);
    });

    public Task OpenSupplierHistoryAsync(int supplierId, DateTime from, DateTime to) => RunAsync(async () =>
    {
        RequireManager();
        CancelPendingFilterRefresh();
        await RefreshSuppliersAsync();
        _appliedPurchaseReport = null;
        PurchaseCostRows.Clear();
        SelectedReportSupplier = Suppliers.FirstOrDefault(item => item.ProveedorID == supplierId);
        ReportStartDate = from;
        ReportEndDate = to;
        ReportProductSearchText = "";
        await RefreshPurchasesAsync();
        await ApplyReportAsync();
    });

    private async Task RefreshProductsAsync()
    {
        _catalog = await _productoService.ObtenerTodosAsync();
        FilterProducts();
    }

    private void FilterProducts()
    {
        var supplierId = SelectedSupplier?.ProveedorID;
        var productId = SelectedProduct?.ProductoID;
        var unitCost = UnitCost;
        var salePrice = SalePrice;
        var matches = supplierId is int id
            ? _catalog.Where(product => product.ProveedorID == id).ToArray()
            : [];
        ReplaceItems(Products, matches);
        SelectedProduct = matches.FirstOrDefault(product => product.ProductoID == productId);
        if (SelectedProduct is not null)
        {
            UnitCost = unitCost;
            SalePrice = salePrice;
        }
    }

    /* Agrega producto al detalle pendiente. */
    [RelayCommand]
    public void AddProduct()
    {
        if (IsBusy) return;
        if (!IsManager || SelectedSupplier is null || SelectedProduct is null ||
            SelectedProduct.ProveedorID != SelectedSupplier.ProveedorID || Quantity <= 0 || UnitCost < 0)
        {
            StatusMessage = "Selecciona un producto del proveedor e indica una cantidad y un costo válidos.";
            return;
        }
        if (SalePrice is decimal price && (price <= 0 || decimal.Round(price, 2) != price))
        {
            StatusMessage = "Indica un precio de venta positivo con hasta dos decimales.";
            return;
        }
        ProductRows.Add(new(SelectedProduct, Quantity, UnitCost, SalePrice));
        Quantity = 1;
        UnitCost = SelectedProduct.Costo ?? 0m;
        StatusMessage = "";
    }

    /* Retira detalle de compra pendiente. */
    [RelayCommand]
    public void RemoveProduct(PurchaseEntryViewModel? row)
    {
        if (IsBusy || row is null) return;
        ProductRows.Remove(row);
    }

    /* Registra compra y actualiza consultas. */
    [RelayCommand]
    public Task RegisterPurchaseAsync() => RunAsync(async () =>
    {
        RequireManager();
        var supplier = SelectedSupplier ?? throw new InvalidOperationException("Selecciona un proveedor.");
        if (ProductRows.Any(row => row.Product.ProveedorID != supplier.ProveedorID))
            throw new InvalidOperationException("Quita del carrito los productos que no correspondan al proveedor seleccionado.");
        var invoice = new FacturaCompra
        {
            ProveedorID = supplier.ProveedorID,
            Fecha = DateTime.Now,
            TipoPago = SelectedPaymentMethod
        };
        var lines = ProductRows.Select(row => new FacturaCompraDetalle
        {
            ProductoID = row.Product.ProductoID,
            Cantidad = row.Quantity,
            CostoUnitario = row.UnitCost
        }).ToArray();
        var salePrices = ProductRows.Where(row => row.SalePrice.HasValue)
            .GroupBy(row => row.Product.ProductoID)
            .Select(group => group.Last())
            .Where(row => row.SalePrice != row.Product.PrecioVenta)
            .ToDictionary(row => row.Product.ProductoID, row => row.SalePrice.GetValueOrDefault());
        await _compraService.RegistrarAsync(invoice, lines, salePrices);
        _purchaseReportSource = null;
        _appliedPurchaseReport = null;
        PurchaseCostRows.Clear();
        ProductRows.Clear();
        await RefreshPurchasesAsync();
        await RefreshProductsAsync();
        SalePrice = SelectedProduct?.PrecioVenta;
        StatusMessage = "Compra registrada.";
    });

    private async Task ApplyReportAsync()
    {
        var supplier = SelectedReportSupplier ?? throw new InvalidOperationException("Selecciona el proveedor del reporte.");
        var from = DateOnly.FromDateTime(ReportStartDate);
        var to = DateOnly.FromDateTime(ReportEndDate);
        _purchaseReportSource = await _reporteService.ObtenerHistorialComprasProveedorAsync(supplier.ProveedorID, from, to);
        ApplyReportFilter();
    }

    private void ApplyReportFilter()
    {
        if (_purchaseReportSource is null || SelectedReportSupplier is not { } supplier) return;
        var from = ReportStartDate;
        var to = ReportEndDate;
        var search = ReportProductSearchText.Trim();
        var criteria = $"{supplier.Nombre} · {from:dd/MM/yyyy} – {to:dd/MM/yyyy}";
        if (search.Length > 0) criteria += $" · Producto: {search}";
        var rows = _purchaseReportSource.Where(row => row.ProductoNombre.Contains(search, StringComparison.OrdinalIgnoreCase)).ToArray();
        ReplaceItems(PurchaseCostRows, rows);
        _appliedPurchaseReport = new(criteria, rows);
    }

    /* Exporta historial de compras seleccionado. */
    [RelayCommand]
    public Task ExportPurchaseReportAsync() => RunAsync(async () =>
        ExportReport(await CreatePurchaseReportAsync()));

    /* Imprime historial de compras seleccionado. */
    [RelayCommand]
    public Task PrintPurchaseReportAsync() => RunAsync(async () =>
        PrintReport(await CreatePurchaseReportAsync()));

    /* Actualiza compras del período consultado. */
    private async Task RefreshPurchasesAsync()
    {
        var purchases = await _compraService.ObtenerPorPeriodoAsync(
            DateOnly.FromDateTime(ReportStartDate), DateOnly.FromDateTime(ReportEndDate));
        var supplierNames = Suppliers.ToDictionary(supplier => supplier.ProveedorID, supplier => supplier.Nombre);
        ReplaceItems(Purchases, purchases.Select(purchase => new CompraReciente(purchase,
            purchase.ProveedorID is int id ? supplierNames.GetValueOrDefault(id) ?? $"Proveedor {id}" : "Sin proveedor")));
    }

    /* Construye documento histórico del proveedor. */
    private async Task<TableReportDocument> CreatePurchaseReportAsync()
    {
        RequireManager();
        if (_appliedPurchaseReport is null) await ApplyReportAsync();
        var snapshot = _appliedPurchaseReport!;
        var rows = snapshot.Rows;
        return new TableReportDocument(await GetReportIssuerAsync(_configuracionService),
            "Historial de compras por proveedor", snapshot.Criteria,
            [new("Fecha"), new("Factura"), new("Producto", 2), new("Cantidad", Numeric: true),
                new("Costo", Numeric: true), new("Anterior", Numeric: true),
                new("Variación %", Numeric: true), new("Total", Numeric: true)],
            rows.Select(row => new ReportRow([row.Fecha.ToString("dd/MM/yyyy"), row.Referencia.TextoParaReporte,
                row.ProductoNombre, row.Cantidad.ToString(), Money(row.CostoUnitario),
                row.CostoAnterior.HasValue ? Money(row.CostoAnterior.Value) : "Sin compra anterior",
                row.VariacionPorcentual?.ToString("N2") ?? "Sin dato", Money(row.Total)])).ToArray(),
            landscape: true, notes: [$"Monto acumulado: {Money(rows.Sum(row => row.Total))}"]);
    }
}

public sealed record CompraReciente(FacturaCompra Compra, string Proveedor);
