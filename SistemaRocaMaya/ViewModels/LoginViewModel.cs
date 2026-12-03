using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.Services.Interfaces;

namespace SistemaRocaMaya.ViewModels;

/*
Coordina accesos de gerencia y empleados mediante las credenciales configuradas.

Atributos:
- _username: Recibe nombre para autenticar gerencia.
- _password: Recibe contraseña temporal del formulario.
- _employeeCode: Recibe código compartido del empleado.
- _isAuthenticated: Indica resultado del acceso solicitado.
- _isDatabaseReady: Indica disponibilidad de datos iniciales.

Métodos:
- LoginViewModel(): Recibe servicio para autenticar accesos.
- SignInAsync(): Autentica gerencia mediante credenciales ingresadas.
- SignInEmployeeAsync(): Autentica empleado mediante código compartido.
*/
public partial class LoginViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _username = "";

    [ObservableProperty]
    private string _password = "";

    [ObservableProperty]
    private string _employeeCode = "";

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private bool _isDatabaseReady;

    [ObservableProperty]
    private string? _usernameError;

    [ObservableProperty]
    private string? _passwordError;

    /* Recibe servicio para autenticar accesos. */
    public LoginViewModel(IAutenticacionService authentication) : base(authentication)
    {
    }

    /* Autentica gerencia mediante credenciales ingresadas. */
    [RelayCommand]
    public Task SignInAsync() => RunAsync(async () =>
    {
        IsAuthenticated = false;
        try
        {
            UsernameError = null;
            PasswordError = null;
            if (Username.Length == 0 || !ManagerCredentials.HasValidUsernameCharacters(Username))
            {
                UsernameError = Username.Length == 0 ? "Ingrese un usuario"
                    : "El usuario solo admite letras, números, guion, guion bajo y punto.";
                return;
            }

            var result = await Authentication.IniciarSesionAsync(Username, Password);
            IsAuthenticated = result == ResultadoAccesoGerencia.Autenticado;
            if (result == ResultadoAccesoGerencia.UsuarioNoExiste)
                UsernameError = "El usuario no existe.";
            else if (result == ResultadoAccesoGerencia.ContraseñaIncorrecta)
                PasswordError = Password.Length == 0 ? "Ingrese contraseña" : "La contraseña es incorrecta";
        }
        finally
        {
            Password = "";
            OnPropertyChanged(nameof(IsManager));
        }
    });

    /* Autentica empleado mediante código compartido. */
    [RelayCommand]
    public Task SignInEmployeeAsync() => RunAsync(async () =>
    {
        IsAuthenticated = false;
        try
        {
            IsAuthenticated = await Authentication.IniciarSesionEmpleadoAsync(EmployeeCode);
        }
        finally
        {
            EmployeeCode = "";
            OnPropertyChanged(nameof(IsManager));
        }
    });
}
