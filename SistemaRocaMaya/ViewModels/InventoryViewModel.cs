using SistemaRocaMaya.Services;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;
using SistemaRocaMaya.Services.Reports;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.ViewModels;

/*
Gestiona productos, existencias y movimientos históricos desde la interfaz administrativa.

Atributos:
- _productoService: Accede al servicio de productos.
- _inventarioService: Accede al servicio de inventario.
- _reporteService: Accede al servicio de reportes.
- _configuracionService: Accede al servicio de configuración.
- _searchText: Recibe criterio textual de búsqueda.
- _selectedProduct: Conserva el producto actualmente seleccionado.
- _editedProduct: Conserva datos del producto editable.
- Products: Agrupa productos disponibles para selección.
- AvailableEntries: Agrupa capas disponibles del inventario.
- SelectedProductHistory: Contiene movimientos del producto seleccionado.

Métodos:
- InventoryViewModel(): Recibe servicios para gestionar inventario.
- LoadAsync(): Carga productos usando filtro actual.
- OnSelectedProductChanged(): Limpia movimientos al cambiar producto.
- New(): Prepara formulario para nuevo producto.
- Edit(): Copia producto seleccionado para edición.
- SaveAsync(): Guarda producto mediante servicio correspondiente.
- LoadHistoryAsync(): Carga capas y movimientos seleccionados.
- ExportKardexAsync(): Exporta movimientos del producto seleccionado.
- PrintKardexAsync(): Imprime movimientos del producto seleccionado.
- CreateKardexAsync(): Construye documento del inventario seleccionado.
- RefreshAsync(): Actualiza productos usando filtro actual.
*/
public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductoService _productoService;
    private readonly IProveedorService _proveedorService;

    [ObservableProperty]
    private bool _showProductCatalog;

    [ObservableProperty]
    private bool _showKardex;

    public ObservableCollection<Proveedor> SupplierOptions { get; } = [];
    public Producto? LastSavedProduct { get; private set; }
    internal string? SaveConfirmation { get; private set; }
    private readonly IInventarioService _inventarioService;
    private readonly IReporteService _reporteService;
    private readonly IConfiguracionService _configuracionService;

    [ObservableProperty]
    private string _searchText = "";

    private IReadOnlyList<Producto> _productCatalog = [];

    [ObservableProperty]
    private Producto? _selectedProduct;

    [ObservableProperty]
    private Producto _editedProduct = ModelFactory.CrearProducto();

    public ObservableCollection<Producto> Products { get; } = [];
    public ObservableCollection<FacturaCompraDetalle> AvailableEntries { get; } = [];
    private ReportSnapshot<FilaKardex>? _appliedKardex;

    public ObservableCollection<FilaKardex> SelectedProductHistory { get; } = [];

    /* Recibe servicios para gestionar inventario. */
    public InventoryViewModel(IProductoService productoService, IInventarioService inventarioService,
        IReporteService reporteService, IConfiguracionService configuracionService, IProveedorService proveedorService,
        IAutenticacionService authentication) : base(authentication)
    {
        _productoService = productoService;
        _proveedorService = proveedorService;
        _inventarioService = inventarioService;
        _reporteService = reporteService;
        _configuracionService = configuracionService;
    }

    internal InventoryViewModel CreateTourPreview(bool isNew)
    {
        var preview = new InventoryViewModel(_productoService, _inventarioService, _reporteService,
            _configuracionService, _proveedorService, Authentication);
        ReplaceItems(preview.SupplierOptions, SupplierOptions);
        if (isNew)
            preview.New();
        else
            preview.Edit(SelectedProduct ?? Products.FirstOrDefault() ?? new Producto
            {
                ProductoID = -1, Nombre = "Producto de ejemplo", Cantidad = 0
            });
        return preview;
    }

    /* Carga productos usando filtro actual. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        if (IsManager)
            ReplaceItems(SupplierOptions, new[] { new Proveedor { Nombre = "Sin proveedor" } }
                .Concat(await _proveedorService.ObtenerTodosAsync()));
        await RefreshAsync();
    });

    partial void OnSearchTextChanged(string value)
    {
        if (!ShowKardex) ApplyProductFilter();
    }

    /* Limpia movimientos al cambiar producto. */
    partial void OnSelectedProductChanged(Producto? value)
    {
        AvailableEntries.Clear();
        SelectedProductHistory.Clear();
        _appliedKardex = null;
    }

    /* Prepara formulario para nuevo producto. */
    [RelayCommand]
    public void New()
    {
        if (IsBusy) return;
        SelectedProduct = null;
        EditedProduct = ModelFactory.CrearProducto();
    }

    /* Copia producto seleccionado para edición. */
    [RelayCommand]
    public void Edit(Producto? product)
    {
        if (IsBusy) return;
        product ??= SelectedProduct;
        if (product is null) return;
        SelectedProduct = product;
        EditedProduct = new Producto
        {
            ProductoID = product.ProductoID,
            ProductoCodigo = product.ProductoCodigo,
            Nombre = product.Nombre,
            PrecioVenta = product.PrecioVenta,
            Costo = product.Costo,
            Cantidad = product.Cantidad,
            ProveedorID = product.ProveedorID
        };
    }

    internal ProductFieldException? ProductError { get; private set; }

    public Task SaveAsync(string costText, string priceText) => RunAsync(async () =>
    {
        RequireManager();
        ProductError = null;
        SaveConfirmation = null;
        LastSavedProduct = null;
        var isNew = EditedProduct.ProductoID == 0;
        try
        {
            LastSavedProduct = isNew ? await _productoService.CrearAsync(EditedProduct, costText, priceText)
                : await _productoService.ActualizarAsync(EditedProduct);
        }
        catch (ProductFieldException exception)
        {
            ProductError = exception;
            return;
        }
        EditedProduct = ModelFactory.CrearProducto();
        await RefreshAsync();
        SaveConfirmation = $"El producto {LastSavedProduct.Nombre} de código {LastSavedProduct.CodigoVisible} ha sido {(isNew ? "creado" : "actualizado")} con éxito.";
    });

    /* Carga capas y movimientos seleccionados. */
    [RelayCommand]
    public Task LoadHistoryAsync() => RunAsync(async () =>
    {
        RequireManager();
        while (SelectedProduct is { } product)
        {
            var entries = await _inventarioService.ObtenerEntradasDisponiblesAsync(product.ProductoID);
            var snapshot = await QueryKardexAsync(product);
            if (SelectedProduct?.ProductoID != product.ProductoID) continue;
            ReplaceItems(AvailableEntries, entries);
            ReplaceItems(SelectedProductHistory, snapshot.Rows);
            _appliedKardex = snapshot;
            return;
        }
    });

    /* Exporta movimientos del producto seleccionado. */
    [RelayCommand]
    public Task ExportKardexAsync() => RunAsync(async () =>
        ExportReport(await CreateKardexAsync()));

    /* Imprime movimientos del producto seleccionado. */
    [RelayCommand]
    public Task PrintKardexAsync() => RunAsync(async () =>
        PrintReport(await CreateKardexAsync()));

    /* Construye documento del inventario seleccionado. */
    private async Task<TableReportDocument> CreateKardexAsync()
    {
        RequireManager();
        var product = SelectedProduct ?? throw new InvalidOperationException("Selecciona un producto.");
        var snapshot = _appliedKardex ?? await QueryKardexAsync(product);
        ReplaceItems(SelectedProductHistory, snapshot.Rows);
        _appliedKardex = snapshot;
        return new TableReportDocument(await GetReportIssuerAsync(_configuracionService), "Kardex PEPS", snapshot.Criteria,
            [new("Fecha"), new("Concepto", 1.6f),
                new("Cantidad", Numeric: true, Group: "Entradas"), new("Costo", Numeric: true, Group: "Entradas"), new("Total", Numeric: true, Group: "Entradas"),
                new("Cantidad", Numeric: true, Group: "Salidas"), new("Costo unit.", Numeric: true, Group: "Salidas"), new("Total", Numeric: true, Group: "Salidas"),
                new("Cantidad", Numeric: true, Group: "Existencias"), new("Costo unit.", Numeric: true, Group: "Existencias"), new("Total", Numeric: true, Group: "Existencias")],
            snapshot.Rows.Select(row => new ReportRow([row.Fecha.ToString("dd/MM/yyyy"), row.Referencia.TextoParaReporte,
                row.Entrada.ToString(), Money(row.CostoEntrada), Money(row.TotalEntrada),
                row.Salida.ToString(), Money(row.CostoSalida), Money(row.TotalSalida),
                row.Existencia.ToString(), Money(row.CostoExistencia), Money(row.TotalExistencia)])).ToArray(), landscape: true);
    }

    private async Task<ReportSnapshot<FilaKardex>> QueryKardexAsync(Producto product)
    {
        var criteria = $"{product.ProductoID} · {product.Nombre} · Todos los movimientos";
        var rows = await _reporteService.ObtenerKardexAsync(product.ProductoID, DateOnly.MinValue, DateOnly.MaxValue);
        return new(criteria, rows.ToArray());
    }

    /* Actualiza productos usando filtro actual. */
    private async Task RefreshAsync()
    {
        SelectedProduct = null;
        _productCatalog = await _productoService.ObtenerTodosAsync();
        ApplyProductFilter();
        AvailableEntries.Clear();
        SelectedProductHistory.Clear();
        _appliedKardex = null;
    }

    private void ApplyProductFilter()
    {
        var search = ShowKardex ? "" : SearchText.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        var matches = _productCatalog.Where(product => ProductoService.CoincideConBusqueda(product, search))
            .OrderByDescending(product => product.ProductoID == id).ToArray();
        if (Products.SequenceEqual(matches)) return;
        SelectedProduct = null;
        ReplaceItems(Products, matches);
    }
}
