using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Gestiona proveedores y consulta sus compras históricas desde formularios administrativos.

Atributos:
- _proveedorService: Accede al servicio de proveedores.
- _compraService: Accede al servicio de compras.
- _searchText: Recibe criterio textual de búsqueda.
- _selectedSupplier: Conserva el proveedor actualmente seleccionado.
- _editedSupplier: Conserva datos del proveedor editable.
- Suppliers: Agrupa proveedores disponibles para selección.
- _startDate: Delimita inicio del período consultado.
- _endDate: Delimita final del período consultado.
- SelectedSupplierPurchases: Agrupa compras del proveedor seleccionado.

Métodos:
- SuppliersViewModel(): Recibe servicios para gestionar proveedores.
- LoadAsync(): Carga proveedores usando filtro actual.
- OnSelectedSupplierChanged(): Limpia compras al cambiar proveedor.
- New(): Prepara formulario para nuevo proveedor.
- Edit(): Copia proveedor seleccionado para edición.
- SaveAsync(): Guarda proveedor mediante servicio correspondiente.
- RefreshAsync(): Actualiza proveedores usando filtro actual.
*/
public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IProveedorService _proveedorService;
    private readonly ICompraService _compraService;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Proveedor? _selectedSupplier;

    [ObservableProperty]
    private Proveedor _editedSupplier = ModelFactory.CrearProveedor();

    public ObservableCollection<Proveedor> Suppliers { get; } = [];

    [ObservableProperty]
    private DateTime _startDate = DateTime.Today.AddMonths(-1);

    [ObservableProperty]
    private DateTime _endDate = DateTime.Today;

    private IReadOnlyList<Proveedor> _supplierCatalog = [];

    public ObservableCollection<FacturaCompra> SelectedSupplierPurchases { get; } = [];

    /* Recibe servicios para gestionar proveedores. */
    public SuppliersViewModel(IProveedorService supplierService, ICompraService compraService, IAutenticacionService authentication)
        : base(authentication)
    {
        _proveedorService = supplierService;
        _compraService = compraService;
    }

    /* Carga proveedores usando filtro actual. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(RefreshAsync);

    partial void OnSearchTextChanged(string value) => ApplySupplierFilter();

    /* Limpia compras al cambiar proveedor. */
    partial void OnSelectedSupplierChanged(Proveedor? value) => SelectedSupplierPurchases.Clear();

    /* Prepara formulario para nuevo proveedor. */
    [RelayCommand]
    public void New()
    {
        if (IsBusy) return;
        SelectedSupplier = null;
        EditedSupplier = ModelFactory.CrearProveedor();
    }

    /* Copia proveedor seleccionado para edición. */
    [RelayCommand]
    public void Edit(Proveedor? supplier)
    {
        if (IsBusy) return;
        supplier ??= SelectedSupplier;
        if (supplier is null) return;
        SelectedSupplier = supplier;
        EditedSupplier = new Proveedor
        {
            ProveedorID = supplier.ProveedorID,
            ProveedorCodigo = supplier.ProveedorCodigo,
            Nombre = supplier.Nombre,
            RTN = supplier.RTN,
            Telefono = supplier.Telefono,
            Correo = supplier.Correo
        };
    }

    /* Guarda proveedor mediante servicio correspondiente. */
    [RelayCommand]
    public Task SaveAsync() => RunAsync(async () =>
    {
        RequireManager();
        if (EditedSupplier.ProveedorID == 0)
            await _proveedorService.CrearAsync(EditedSupplier);
        else
            await _proveedorService.ActualizarAsync(EditedSupplier);
        EditedSupplier = ModelFactory.CrearProveedor();
        await RefreshAsync();
        StatusMessage = "Proveedor guardado.";
    });

    /* Carga compras del proveedor seleccionado. */
    [RelayCommand]
    public Task LoadPurchasesAsync() => RunAsync(async () =>
    {
        RequireManager();
        var supplier = SelectedSupplier ?? throw new InvalidOperationException("Selecciona un proveedor.");
        var purchases = await _compraService.ObtenerPorProveedorAsync(supplier.ProveedorID,
            DateOnly.FromDateTime(StartDate), DateOnly.FromDateTime(EndDate));
        if (SelectedSupplier?.ProveedorID != supplier.ProveedorID) return;
        ReplaceItems(SelectedSupplierPurchases, purchases);
    });

    /* Actualiza proveedores usando filtro actual. */
    private async Task RefreshAsync()
    {
        RequireManager();
        _supplierCatalog = await _proveedorService.ObtenerTodosAsync();
        ApplySupplierFilter();
    }

    private void ApplySupplierFilter()
    {
        var search = SearchText.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        ReplaceItems(Suppliers, _supplierCatalog.Where(supplier => ProveedorService.CoincideConBusqueda(supplier, search))
            .OrderByDescending(supplier => supplier.ProveedorID == id));
        SelectedSupplier = null;
    }
}
