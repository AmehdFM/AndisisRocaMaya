using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

public partial class SuppliersViewModel : ViewModelBase
{
    private readonly IProveedorService _proveedorService;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Proveedor? _selectedSupplier;

    [ObservableProperty]
    private Proveedor _editedSupplier = ModelFactory.CrearProveedor();

    public ObservableCollection<Proveedor> Suppliers { get; } = [];
    internal string? SaveConfirmation { get; private set; }

    private IReadOnlyList<Proveedor> _supplierCatalog = [];

    public SuppliersViewModel(IProveedorService supplierService, IAutenticacionService authentication)
        : base(authentication)
    {
        _proveedorService = supplierService;
    }

    /* Carga proveedores usando filtro actual. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(RefreshAsync);

    partial void OnSearchTextChanged(string value) => ApplySupplierFilter(preserveDraft: true);

    public void New()
    {
        if (IsBusy) return;
        SelectedSupplier = null;
        EditedSupplier = ModelFactory.CrearProveedor();
    }

    partial void OnSelectedSupplierChanged(Proveedor? value)
    {
        EditedSupplier = value is null ? ModelFactory.CrearProveedor() : new Proveedor
        {
            ProveedorID = value.ProveedorID,
            ProveedorCodigo = value.ProveedorCodigo,
            Nombre = value.Nombre,
            RTN = value.RTN,
            Telefono = value.Telefono,
            Correo = value.Correo
        };
    }

    /* Guarda proveedor mediante servicio correspondiente. */
    [RelayCommand]
    public Task SaveAsync() => RunAsync(async () =>
    {
        RequireManager();
        SaveConfirmation = null;
        var isNew = EditedSupplier.ProveedorID == 0;
        var saved = isNew ? await _proveedorService.CrearAsync(EditedSupplier)
            : await _proveedorService.ActualizarAsync(EditedSupplier);
        await RefreshAsync();
        if (SelectedSupplier is null) EditedSupplier = ModelFactory.CrearProveedor();
        SaveConfirmation = $"El proveedor {saved.Nombre} de código {saved.ProveedorCodigo} ha sido {(isNew ? "creado" : "actualizado")} con éxito.";
    });

    /* Actualiza proveedores usando filtro actual. */
    private async Task RefreshAsync()
    {
        RequireManager();
        _supplierCatalog = await _proveedorService.ObtenerTodosAsync();
        ApplySupplierFilter();
    }

    private void ApplySupplierFilter(bool preserveDraft = false)
    {
        var search = SearchText.Trim();
        int? id = int.TryParse(search, out var number) ? number : null;
        var selectedId = SelectedSupplier?.ProveedorID;
        var draft = EditedSupplier;
        ReplaceItems(Suppliers, _supplierCatalog.Where(supplier => ProveedorService.CoincideConBusqueda(supplier, search))
            .OrderByDescending(supplier => supplier.ProveedorID == id));
        SelectedSupplier = Suppliers.FirstOrDefault(supplier => supplier.ProveedorID == selectedId);
        if (preserveDraft && SelectedSupplier is not null) EditedSupplier = draft;
    }
}
