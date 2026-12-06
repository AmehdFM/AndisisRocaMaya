using System.Collections.ObjectModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Services;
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
- _selectedPaymentMethod: Conserva forma de pago seleccionada.
- _quantity: Recibe cantidad de producto solicitada.
- _unitCost: Recibe costo unitario del detalle.
- _reportStartDate: Delimita inicio del reporte solicitado.
- _reportEndDate: Delimita final del reporte solicitado.
- Suppliers: Agrupa proveedores disponibles para selección.
- Products: Agrupa productos disponibles para selección.
- ProductRows: Agrupa detalles de compra pendientes.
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
    private PurchaseHistoryOption? _selectedReportSupplier = AllSuppliers;

    [ObservableProperty]
    private PurchaseHistoryOption? _selectedReportProduct = AllProducts;

    [ObservableProperty]
    private TipoPago _selectedPaymentMethod = TipoPago.Contado;

    [ObservableProperty]
    private int _quantity = 1;

    [ObservableProperty]
    private decimal _unitCost;

    [ObservableProperty]
    private decimal? _salePrice;

    [ObservableProperty]
    private DateTime _reportStartDate = DateTime.Today;

    [ObservableProperty]
    private DateTime _reportEndDate = DateTime.Today;

    private IReadOnlyList<Producto> _catalog = [];

    public ObservableCollection<Proveedor> Suppliers { get; } = [];
    public ObservableCollection<Producto> Products { get; } = [];
    public ObservableCollection<PurchaseEntryViewModel> ProductRows { get; } = [];
    private static readonly PurchaseHistoryOption AllSuppliers = new(null, "Todos los proveedores");
    private static readonly PurchaseHistoryOption AllProducts = new(null, "Todos los productos");
    public ObservableCollection<PurchaseHistoryOption> ReportSuppliers { get; } = [AllSuppliers];
    public ObservableCollection<PurchaseHistoryOption> ReportProducts { get; } = [AllProducts];
    private ReportSnapshot<HistorialCompraProveedor>? _appliedPurchaseReport;
    private IReadOnlyList<HistorialCompraProveedor>? _purchaseReportSource;

    public ObservableCollection<HistorialCompraProveedor> PurchaseCostRows { get; } = [];
    public ListCollectionView PurchaseHistory { get; }
    public IReadOnlyList<TipoPago> PaymentMethods { get; } = Enum.GetValues<TipoPago>();
    public bool HasSupplier => SelectedSupplier is not null;
    public bool CanChangeSupplier => ProductRows.Count == 0;
    public string PurchaseTotalText => Money(ProductRows.Sum(row => row.LineTotal));
    internal decimal? PreviousSalePrice => ProductRows.LastOrDefault(row =>
        row.Product.ProductoID == SelectedProduct?.ProductoID && row.SalePrice.HasValue)?.SalePrice ?? SelectedProduct?.PrecioVenta;
    internal decimal MinimumPurchasePrice => ProductRows.Where(row => row.Product.ProductoID == SelectedProduct?.ProductoID)
        .Select(row => row.UnitCost).DefaultIfEmpty().Max();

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
        PurchaseHistory = new ListCollectionView(PurchaseCostRows);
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
    });

    public Task ReloadSuppliersAsync() => RunAsync(async () =>
    {
        RequireManager();
        InvalidateHistory();
        await RefreshSuppliersAsync();
    });

    private async Task RefreshSuppliersAsync()
    {
        var supplierId = SelectedSupplier?.ProveedorID;
        var reportSupplierId = SelectedReportSupplier?.Id;
        ReplaceItems(Suppliers, await _proveedorService.ObtenerTodosAsync());
        SelectedSupplier = Suppliers.FirstOrDefault(item => item.ProveedorID == supplierId);
        ReplaceItems(ReportSuppliers, new[] { AllSuppliers }
            .Concat(Suppliers.Select(supplier => new PurchaseHistoryOption(supplier.ProveedorID, supplier.Nombre ?? ""))));
        SelectedReportSupplier = ReportSuppliers.FirstOrDefault(supplier => supplier.Id == reportSupplierId) ?? AllSuppliers;
    }

    partial void OnSelectedSupplierChanged(Proveedor? value) => FilterProducts();

    partial void OnSelectedReportSupplierChanged(PurchaseHistoryOption? value)
    {
        if (value is null) return;
        RefreshReportProducts(AllProducts.Id);
        ApplyReportFilter();
    }

    partial void OnSelectedReportProductChanged(PurchaseHistoryOption? value)
    {
        if (value is not null) ApplyReportFilter();
    }

    partial void OnReportStartDateChanged(DateTime value) => OnHistoryDatesChanged();
    partial void OnReportEndDateChanged(DateTime value) => OnHistoryDatesChanged();

    private void OnHistoryDatesChanged()
    {
        InvalidateHistory();
        ScheduleFilterRefresh(RefreshHistoryAsync);
    }

    private void InvalidateHistory()
    {
        _purchaseReportSource = null;
        _appliedPurchaseReport = null;
        PurchaseCostRows.Clear();
    }

    private Task RefreshHistoryAsync() => RunAsync(LoadHistoryAsync);

    internal Task LoadHistoryIfNeededAsync() => _purchaseReportSource is null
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

    public Task OpenSupplierHistoryAsync(int supplierId)
    {
        SelectedReportSupplier = ReportSuppliers.FirstOrDefault(supplier => supplier.Id == supplierId) ?? AllSuppliers;
        SelectedReportProduct = AllProducts;
        return LoadHistoryIfNeededAsync();
    }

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
            SelectedProduct.ProveedorID != SelectedSupplier.ProveedorID || Quantity <= 0 || UnitCost < 0 || decimal.Round(UnitCost, 2) != UnitCost)
        {
            StatusMessage = "Selecciona un producto del proveedor e indica una cantidad y un costo válidos.";
            return;
        }
        if (SalePrice is decimal price && (price <= 0 || decimal.Round(price, 2) != price))
        {
            StatusMessage = "Indica un precio de venta positivo con hasta dos decimales.";
            return;
        }
        if ((SalePrice ?? PreviousSalePrice) < Math.Max(UnitCost, MinimumPurchasePrice))
        {
            StatusMessage = ProductoService.SalePriceBelowCost;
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
        InvalidateHistory();
        ProductRows.Clear();
        await RefreshProductsAsync();
        SalePrice = SelectedProduct?.PrecioVenta;
        StatusMessage = "Compra registrada.";
    });

    private async Task LoadHistoryAsync()
    {
        RequireManager();
        CancelPendingFilterRefresh();
        var from = DateOnly.FromDateTime(ReportStartDate);
        var to = DateOnly.FromDateTime(ReportEndDate);
        _purchaseReportSource = await _reporteService.ObtenerHistorialComprasProveedorAsync(null, from, to);
        RefreshReportProducts(SelectedReportProduct?.Id);
        ApplyReportFilter();
    }

    private void RefreshReportProducts(int? selectedProductId)
    {
        var supplierId = SelectedReportSupplier?.Id;
        var products = _catalog.Where(product => supplierId is null || product.ProveedorID == supplierId)
            .Select(product => new PurchaseHistoryOption(product.ProductoID, product.Nombre ?? ""));
        var purchased = (_purchaseReportSource ?? []).Where(row => supplierId is null || row.ProveedorID == supplierId)
            .Select(row => new PurchaseHistoryOption(row.ProductoID, row.ProductoNombre));
        ReplaceItems(ReportProducts, new[] { AllProducts }.Concat(products.Concat(purchased)
            .DistinctBy(product => product.Id).OrderBy(product => product.Name)));
        SelectedReportProduct = ReportProducts.FirstOrDefault(product => product.Id == selectedProductId) ?? AllProducts;
    }

    private void ApplyReportFilter()
    {
        if (_purchaseReportSource is null) return;
        var supplier = SelectedReportSupplier ?? AllSuppliers;
        var product = SelectedReportProduct ?? AllProducts;
        var rows = _purchaseReportSource.Where(row => (supplier.Id is null || row.ProveedorID == supplier.Id)
                && (product.Id is null || row.ProductoID == product.Id))
            .OrderByDescending(row => row.Fecha).ThenByDescending(row => row.FacturaCompraID);
        var groupByProduct = supplier.Id.HasValue && product.Id is null;
        var ordered = groupByProduct
            ? rows.OrderBy(row => row.ProductoNombre).ThenBy(row => row.ProductoID).ToArray()
            : rows.ToArray();

        if (groupByProduct && PurchaseHistory.GroupDescriptions.Count == 0)
            PurchaseHistory.GroupDescriptions.Add(new PropertyGroupDescription(nameof(HistorialCompraProveedor.ProductoID)));
        else if (!groupByProduct)
            PurchaseHistory.GroupDescriptions.Clear();
        ReplaceItems(PurchaseCostRows, ordered);
        var criteria = $"{supplier.Name} · {product.Name} · {ReportStartDate:dd/MM/yyyy} – {ReportEndDate:dd/MM/yyyy}";
        _appliedPurchaseReport = new(criteria, ordered);
    }

    /* Exporta historial de compras seleccionado. */
    [RelayCommand]
    public Task ExportPurchaseReportAsync() => RunAsync(async () =>
        ExportReport(await CreatePurchaseReportAsync()));

    /* Imprime historial de compras seleccionado. */
    [RelayCommand]
    public Task PrintPurchaseReportAsync() => RunAsync(async () =>
        PrintReport(await CreatePurchaseReportAsync()));

    /* Construye documento histórico del proveedor. */
    private async Task<TableReportDocument> CreatePurchaseReportAsync()
    {
        RequireManager();
        if (_appliedPurchaseReport is null) await LoadHistoryAsync();
        var snapshot = _appliedPurchaseReport!;
        var rows = snapshot.Rows;
        return new TableReportDocument(await GetReportIssuerAsync(_configuracionService),
            "Historial de compras", snapshot.Criteria,
            [new("Fecha", 1.3f), new("Factura"), new("Proveedor", 1.4f), new("Producto", 1.7f), new("Cantidad", Numeric: true),
                new("Costo", Numeric: true), new("Anterior", Numeric: true),
                new("Variación %", Numeric: true), new("Total", Numeric: true)],
            rows.Select(row => new ReportRow([row.Fecha.ToString("dd/MM/yyyy HH:mm"), row.Referencia.TextoParaReporte,
                row.ProveedorNombre, row.ProductoNombre, row.Cantidad.ToString(), Money(row.CostoUnitario),
                row.CostoAnterior.HasValue ? Money(row.CostoAnterior.Value) : "Sin compra anterior",
                row.VariacionPorcentual?.ToString("N2") ?? "Sin dato", Money(row.Total)])).ToArray(),
            landscape: true, notes: [$"Monto acumulado: {Money(rows.Sum(row => row.Total))}"]);
    }
}

public sealed record PurchaseHistoryOption(int? Id, string Name);
