using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina navegación, pantallas y sesión según los permisos del acceso.

Atributos:
- _cajaService: Accede al servicio de caja.
- _currentSectionTitle: Conserva título de sección activa.
- _currentViewModel: Conserva presentación visual actualmente activa.
- _isSidebarExpanded: Indica expansión del menú lateral.
- _isFocusMode: Indica modo visual de caja.
- _isSignedOut: Indica finalización de sesión actual.
- Sections: Enumera secciones disponibles para navegación.
- Dashboard: Proporciona presentación del resumen operativo.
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
    private readonly ICajaService _cajaService;

    [ObservableProperty]
    private string _currentSectionTitle = "";

    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth))]
    private bool _isSidebarExpanded = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth))]
    private bool _isFocusMode;

    [ObservableProperty]
    private bool _isSignedOut;

    public ObservableCollection<string> Sections { get; } = [];
    public DashboardViewModel Dashboard { get; }
    public PosViewModel Pos { get; }
    public CustomersViewModel Customers { get; }
    public CreditsViewModel Credits { get; }
    public InventoryViewModel Inventory { get; }
    public PurchasesViewModel Purchases { get; }
    public SuppliersViewModel Suppliers { get; }
    public SalesViewModel Sales { get; }
    public AccountingViewModel Accounting { get; }
    public SettingsViewModel Settings { get; }
    public double SidebarWidth => IsFocusMode ? 0 : IsSidebarExpanded ? 232 : 64;
    public string SessionLabel => Authentication.EsModoEmpleado ? "Empleado" : Authentication.UsuarioActual?.Nombre ?? "";

    /* Recibe servicios y pantallas disponibles. */
    public ShellViewModel(IAutenticacionService authentication, ICajaService cajaService,
        DashboardViewModel dashboard, PosViewModel pos, CustomersViewModel customers,
        CreditsViewModel credits, InventoryViewModel inventory, PurchasesViewModel purchases,
        SuppliersViewModel suppliers, SalesViewModel sales, AccountingViewModel accounting,
        SettingsViewModel settings) : base(authentication)
    {
        _cajaService = cajaService;
        Dashboard = dashboard;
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
            ? new[] { "Resumen", "Caja", "Ventas", "Clientes", "Crédito", "Inventario", "Compras", "Proveedores" }
                .Concat(AccountingViewModel.Sections).Append("Kardex PEPS").Append("Configuración")
            : new[] { "Caja", "Clientes", "Crédito", "Inventario" };
        ReplaceItems(Sections, sections);
        await ActivateSectionAsync(IsManager ? "Resumen" : "Caja");
    });

    /* Cambia sección cuando está disponible. */
    [RelayCommand]
    public Task NavigateAsync(string? section) => RunAsync(async () =>
    {
        if (CurrentViewModel?.IsBusy == true)
            throw new InvalidOperationException("Espera a que termine la operación actual.");
        await ActivateSectionAsync(section ?? "");
    });

    /* Alterna expansión del menú lateral. */
    [RelayCommand]
    public void ToggleSidebar()
    {
        IsSidebarExpanded = !IsSidebarExpanded;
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
        if (await _cajaService.ObtenerSesionAbiertaAsync() is not null)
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
        if (!Sections.Contains(section)) throw new InvalidOperationException("No tienes acceso a esta sección.");
        if (AccountingViewModel.Sections.Contains(section))
        {
            Accounting.SelectSection(section);
            CurrentViewModel = Accounting;
        }
        else
        {
            CurrentViewModel = section switch
            {
                "Resumen" => Dashboard,
                "Caja" => Pos,
                "Ventas" => Sales,
                "Clientes" => Customers,
                "Crédito" => Credits,
                "Inventario" or "Kardex PEPS" => Inventory,
                "Compras" => Purchases,
                "Proveedores" => Suppliers,
                "Configuración" => Settings,
                _ => throw new InvalidOperationException("Sección no encontrada.")
            };
        }
        CurrentSectionTitle = section;
        IsFocusMode = false;
        await CurrentViewModel.LoadAsync();
    }
}
