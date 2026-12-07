using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly IConfiguracionService _configuracionService;
    private readonly IUsuarioService _usuarioService;

    [ObservableProperty]
    private Configuracion _configuration = ModelFactory.CrearConfiguracion();

    [ObservableProperty]
    private string _employeeAccessCode = "";

    [ObservableProperty]
    private string _authorizationCode = "";

    public string CurrentUsername => Authentication.UsuarioActual?.NombreUsuario ?? "";
    public IReadOnlyList<TipoPeriodoContable> PeriodTypes { get; } = Enum.GetValues<TipoPeriodoContable>();

    /* Recibe servicios para gestionar configuración. */
    public SettingsViewModel(IConfiguracionService configuracionService, IUsuarioService usuarioService,
        IAutenticacionService authentication) : base(authentication)
    {
        _configuracionService = configuracionService;
        _usuarioService = usuarioService;
    }

    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        if (Authentication.EsModoEmpleado) return;
        RequireManager();
        Configuration = await _configuracionService.ObtenerAsync() ?? new Configuracion
        {
            PorcentajeISV = 0m,
            TipoPeriodoContable = TipoPeriodoContable.Mensual,
            PermitirEmpleadoAbrirCaja = false,
            PermitirEmpleadoCobrarCredito = false
        };
        OnPropertyChanged(nameof(CurrentUsername));
    });

    /* Guarda configuración empresarial del formulario. */
    [RelayCommand]
    public Task SaveConfigurationAsync() => RunAsync(async () =>
    {
        RequireManager();
        await _configuracionService.ActualizarAsync(Configuration);
        Configuration = (await _configuracionService.ObtenerAsync())!;
        StatusMessage = "Configuración guardada.";
    });

    public Task ChangePasswordAsync(string password) => RunAsync(async () =>
    {
        RequireManager();
        var user = Authentication.UsuarioActual ?? throw new InvalidOperationException("Inicie sesión para cambiar su contraseña.");
        await _usuarioService.CambiarContrasenaAsync(user.UsuarioID, password);
        StatusMessage = "Contraseña actualizada.";
    });

    /* Actualiza código compartido del empleado. */
    [RelayCommand]
    public Task ChangeEmployeeCodeAsync() => RunAsync(async () =>
    {
        RequireManager();
        try
        {
            await _configuracionService.CambiarCodigoAccesoEmpleadoAsync(EmployeeAccessCode);
            StatusMessage = "Código de acceso de empleado actualizado.";
        }
        finally
        {
            EmployeeAccessCode = "";
        }
    });

    /* Actualiza código para autorizar operaciones. */
    [RelayCommand]
    public Task ChangeAuthorizationCodeAsync() => RunAsync(async () =>
    {
        RequireManager();
        try
        {
            await _configuracionService.CambiarCodigoAutorizacionAsync(AuthorizationCode);
            StatusMessage = "Código de autorización actualizado.";
        }
        finally
        {
            AuthorizationCode = "";
        }
    });
}
