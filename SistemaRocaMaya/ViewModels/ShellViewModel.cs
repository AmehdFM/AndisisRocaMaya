using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Assets;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina navegación, pantallas y sesión según los permisos del acceso.

Atributos:
- _cajaService: Accede al servicio de caja.
- _currentSectionTitle: Conserva título de sección activa.
- _currentViewModel: Conserva presentación visual actualmente activa.
- _isSidebarExpanded: Conserva la preferencia de expansión del menú lateral.
- _availableSidebarWidth: Conserva el ancho de menú que admite la ventana.
- _isFocusMode: Indica modo visual de caja.
- _isSignedOut: Indica finalización de sesión actual.
- Sections: Enumera secciones disponibles para navegación.
- Pos: Proporciona presentación para registrar ventas.
- Customers: Proporciona presentación de clientes registrados.
- Credits: Proporciona presentación de créditos pendientes.
- Inventory: Proporciona presentación del inventario disponible.
- Purchases: Proporciona presentación de compras registradas.
- Suppliers: Proporciona presentación de proveedores registrados.
- Sales: Proporciona presentación de ventas registradas.
- Accounting: Proporciona presentación de consultas contables.
- Settings: Proporciona presentación de configuración administrativa.
- SidebarWidth: Calcula ancho del menú lateral.
- SessionLabel: Presenta identificación de sesión actual.

Métodos:
- ShellViewModel(): Recibe servicios y pantallas disponibles.
- LoadAsync(): Prepara navegación según sesión autenticada.
- NavigateAsync(): Cambia sección cuando está disponible.
- ToggleSidebar(): Alterna expansión del menú lateral.
- ToggleFocus(): Alterna enfoque exclusivo de caja.
- ExitFocus(): Desactiva enfoque exclusivo de caja.
- SignOutAsync(): Finaliza sesión verificando caja cerrada.
- ActivateSectionAsync(): Selecciona pantalla y carga datos.
*/
public partial class ShellViewModel : ViewModelBase
{
    internal const string SettingsSection = "Configuración";
    internal const string KardexSection = "Hojas de Kardex";

    private readonly ICajaService _cajaService;
    private int _availableSidebarWidth = RocaMayaTokens.Layout.Sidebar.Expanded;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedNavigationSection))]
    private string _currentSectionTitle = "";

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth), nameof(ShowSidebarLabels))]
    private bool _isSidebarExpanded = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth), nameof(ShowSidebarLabels))]
    private bool _isFocusMode;

    [ObservableProperty]
    private bool _isSignedOut;

    public ObservableCollection<string> Sections { get; } = [];
    public PosViewModel Pos { get; }
    public CustomersViewModel Customers { get; }
    public CreditsViewModel Credits { get; }
    public InventoryViewModel Inventory { get; }
    public PurchasesViewModel Purchases { get; }
    public SuppliersViewModel Suppliers { get; }
    public SalesViewModel Sales { get; }
    public AccountingViewModel Accounting { get; }
    public SettingsViewModel Settings { get; }
    public string? SelectedNavigationSection => Sections.Contains(CurrentSectionTitle) ? CurrentSectionTitle : null;
    public bool CanExpandSidebar => _availableSidebarWidth > RocaMayaTokens.Layout.Sidebar.Collapsed;
    public bool ShowSidebarLabels => !IsFocusMode && IsSidebarExpanded && CanExpandSidebar;
    public double SidebarWidth => IsFocusMode
        ? 0
        : ShowSidebarLabels ? _availableSidebarWidth : RocaMayaTokens.Layout.Sidebar.Collapsed;
    public bool IsEmployee => Authentication.EsModoEmpleado;
    public string SessionLabel => Authentication.EsModoEmpleado ? "Empleado" : Authentication.UsuarioActual?.Nombre ?? "";

    /* Recibe servicios y pantallas disponibles. */
    public ShellViewModel(IAutenticacionService authentication, ICajaService cajaService,
        PosViewModel pos, CustomersViewModel customers,
        CreditsViewModel credits, InventoryViewModel inventory, PurchasesViewModel purchases,
        SuppliersViewModel suppliers, SalesViewModel sales, AccountingViewModel accounting,
        SettingsViewModel settings) : base(authentication)
    {
        _cajaService = cajaService;
        Pos = pos;
        Customers = customers;
        Credits = credits;
        Inventory = inventory;
        Purchases = purchases;
        Suppliers = suppliers;
        Sales = sales;
        Accounting = accounting;
        Settings = settings;
    }

    /* Prepara navegación según sesión autenticada. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        if (!IsManager && !Authentication.EsModoEmpleado)
            throw new InvalidOperationException("Inicia sesión antes de abrir el sistema.");
        IsSignedOut = false;
        OnPropertyChanged(nameof(SessionLabel));
        var sections = IsManager
            ? new[] { "Ventas", "Clientes", "Crédito", "Productos", "Compras" }
                .Concat(AccountingViewModel.Sections).Append(KardexSection)
            : new[] { "Caja", "Crédito", "Inventario" };
        ReplaceItems(Sections, sections);
        await ActivateSectionAsync(IsManager ? "Ventas" : "Caja");
    });

    /* Cambia sección cuando está disponible. */
    [RelayCommand]
    public Task NavigateAsync(string? section) => RunAsync(async () =>
    {
        if (CurrentViewModel?.IsBusy == true)
            throw new InvalidOperationException("Espera a que termine la operación actual.");
        await ActivateSectionAsync(section ?? "");
    });

    internal void UpdateSidebarViewport(double widthInDip)
    {
        var width = widthInDip switch
        {
            < RocaMayaTokens.Layout.Breakpoints.CollapseBelow => RocaMayaTokens.Layout.Sidebar.Collapsed,
            < RocaMayaTokens.Layout.Breakpoints.IntermediateBelow => RocaMayaTokens.Layout.Sidebar.Intermediate,
            _ => RocaMayaTokens.Layout.Sidebar.Expanded
        };

        if (width == _availableSidebarWidth) return;
        _availableSidebarWidth = width;
        OnPropertyChanged(nameof(CanExpandSidebar));
        OnPropertyChanged(nameof(ShowSidebarLabels));
        OnPropertyChanged(nameof(SidebarWidth));
    }

    /* Alterna la preferencia de expansión cuando hay espacio. */
    [RelayCommand]
    public void ToggleSidebar()
    {
        if (CanExpandSidebar) IsSidebarExpanded = !IsSidebarExpanded;
    }

    /* Alterna enfoque exclusivo de caja. */
    [RelayCommand]
    public void ToggleFocus()
    {
        if (CurrentViewModel == Pos) IsFocusMode = !IsFocusMode;
    }

    /* Desactiva enfoque exclusivo de caja. */
    [RelayCommand]
    public void ExitFocus()
    {
        IsFocusMode = false;
    }

    /* Finaliza sesión verificando caja cerrada. */
    [RelayCommand]
    public Task SignOutAsync() => RunAsync(async () =>
    {
        if (CurrentViewModel?.IsBusy == true)
            throw new InvalidOperationException("Espera a que termine la operación actual.");
        if (Authentication.EsModoEmpleado && await _cajaService.ObtenerSesionAbiertaAsync() is not null)
            throw new InvalidOperationException("Cierra la caja antes de cerrar sesión.");
        Pos.ClearCart();
        Authentication.CerrarSesion();
        Sections.Clear();
        CurrentViewModel = null;
        CurrentSectionTitle = "";
        IsFocusMode = false;
        IsSignedOut = true;
        OnPropertyChanged(nameof(IsManager));
    });

    /* Selecciona pantalla y carga datos. */
    private async Task ActivateSectionAsync(string section)
    {
        if (section == SettingsSection ? !IsManager && !Authentication.EsModoEmpleado : !Sections.Contains(section))
            throw new InvalidOperationException("No tienes acceso a esta sección.");
        if (AccountingViewModel.Sections.Contains(section))
        {
            Accounting.SelectSection(section);
            CurrentViewModel = Accounting;
        }
        else
        {
            CurrentViewModel = section switch
            {
                "Caja" => Pos,
                "Ventas" => Sales,
                "Clientes" => Customers,
                "Crédito" => Credits,
                "Productos" or "Inventario" or KardexSection => Inventory,
                "Compras" => Purchases,
                SettingsSection => Settings,
                _ => throw new InvalidOperationException("Sección no encontrada.")
            };
        }
        Inventory.ShowKardex = section == KardexSection;
        Inventory.ShowProductCatalog = section == "Productos";
        CurrentSectionTitle = section;
        IsFocusMode = false;
        await CurrentViewModel.LoadAsync();
    }
}
