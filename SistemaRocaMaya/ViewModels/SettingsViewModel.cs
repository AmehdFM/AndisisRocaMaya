using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Gestiona configuración empresarial, usuarios y credenciales desde la interfaz administrativa.

Atributos:
- _configuracionService: Accede al servicio de configuración.
- _usuarioService: Accede al servicio de usuarios.
- _configuration: Conserva configuración empresarial para edición.
- _editedUser: Conserva datos del usuario editable.
- _password: Recibe contraseña temporal del formulario.
- _employeeAccessCode: Recibe nuevo código del empleado.
- _authorizationCode: Recibe código para autorizar operaciones.
- Users: Agrupa usuarios registrados del sistema.
- PeriodTypes: Ofrece períodos contables de configuración.

Métodos:
- SettingsViewModel(): Recibe servicios para gestionar configuración.
- LoadAsync(): Carga configuración y usuarios registrados.
- SaveConfigurationAsync(): Guarda configuración empresarial del formulario.
- NewUser(): Prepara formulario para nuevo usuario.
- EditUser(): Copia usuario seleccionado para edición.
- SaveUserAsync(): Guarda usuario mediante servicio correspondiente.
- ChangePasswordAsync(): Actualiza contraseña del usuario editado.
- ToggleUserStateAsync(): Alterna estado permitido del usuario.
- ChangeEmployeeCodeAsync(): Actualiza código compartido del empleado.
- ChangeAuthorizationCodeAsync(): Actualiza código para autorizar operaciones.
*/
public partial class SettingsViewModel : ViewModelBase
{
    private readonly IConfiguracionService _configuracionService;
    private readonly IUsuarioService _usuarioService;

    [ObservableProperty]
    private Configuracion _configuration = ModelFactory.CrearConfiguracion();

    [ObservableProperty]
    private Usuario _editedUser = ModelFactory.CrearUsuario();

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    private string _employeeAccessCode = "";

    [ObservableProperty]
    private string _authorizationCode = "";

    public ObservableCollection<Usuario> Users { get; } = [];
    public IReadOnlyList<TipoPeriodoContable> PeriodTypes { get; } = Enum.GetValues<TipoPeriodoContable>();

    /* Recibe servicios para gestionar configuración. */
    public SettingsViewModel(IConfiguracionService configuracionService, IUsuarioService usuarioService,
        IAutenticacionService authentication) : base(authentication)
    {
        _configuracionService = configuracionService;
        _usuarioService = usuarioService;
    }

    /* Carga configuración y usuarios registrados. */
    [RelayCommand]
    public override Task LoadAsync() => RunAsync(async () =>
    {
        RequireManager();
        Configuration = await _configuracionService.ObtenerAsync() ?? new Configuracion
        {
            PorcentajeISV = 0m,
            TipoPeriodoContable = TipoPeriodoContable.Mensual,
            PermitirEmpleadoAbrirCaja = false,
            PermitirEmpleadoCobrarCredito = false
        };
        ReplaceItems(Users, await _usuarioService.ObtenerTodosAsync());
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

    /* Prepara formulario para nuevo usuario. */
    [RelayCommand]
    public void NewUser()
    {
        if (IsBusy) return;
        EditedUser = new Usuario { Activo = true };
        Password = "";
    }

    /* Copia usuario seleccionado para edición. */
    [RelayCommand]
    public void EditUser(Usuario? user)
    {
        if (IsBusy || user is null) return;
        EditedUser = new Usuario
        {
            UsuarioID = user.UsuarioID,
            UsuarioCodigo = user.UsuarioCodigo,
            Nombre = user.Nombre,
            NombreUsuario = user.NombreUsuario,
            Activo = user.Activo
        };
        Password = "";
    }

    /* Guarda usuario mediante servicio correspondiente. */
    [RelayCommand]
    public Task SaveUserAsync() => RunAsync(async () =>
    {
        RequireManager();
        try
        {
            if (EditedUser.UsuarioID == 0)
                await _usuarioService.CrearAsync(EditedUser, Password);
            else
                await _usuarioService.ActualizarAsync(EditedUser);
            EditedUser = new Usuario { Activo = true };
            ReplaceItems(Users, await _usuarioService.ObtenerTodosAsync());
            StatusMessage = "Usuario guardado.";
        }
        finally
        {
            Password = "";
        }
    });

    /* Actualiza contraseña del usuario editado. */
    [RelayCommand]
    public Task ChangePasswordAsync() => RunAsync(async () =>
    {
        RequireManager();
        try
        {
            await _usuarioService.CambiarContrasenaAsync(EditedUser.UsuarioID, Password);
            StatusMessage = "Contraseña actualizada.";
        }
        finally
        {
            Password = "";
        }
    });

    /* Alterna estado permitido del usuario. */
    [RelayCommand]
    public Task ToggleUserStateAsync(Usuario? user) => RunAsync(async () =>
    {
        RequireManager();
        if (user is null) throw new InvalidOperationException("Selecciona un usuario.");
        if (user.UsuarioID == Authentication.UsuarioActual?.UsuarioID)
            throw new InvalidOperationException("No puedes cambiar el estado del usuario con sesión abierta.");
        await _usuarioService.CambiarEstadoAsync(user.UsuarioID, user.Activo != true);
        ReplaceItems(Users, await _usuarioService.ObtenerTodosAsync());
        StatusMessage = "Estado del usuario actualizado.";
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
