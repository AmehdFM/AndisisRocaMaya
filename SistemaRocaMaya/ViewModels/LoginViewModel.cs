using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
            IsAuthenticated = await Authentication.IniciarSesionAsync(Username, Password) is not null;
            if (!IsAuthenticated) StatusMessage = "Usuario o contraseña incorrectos.";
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
            if (!IsAuthenticated) StatusMessage = "El código de empleado no es válido.";
        }
        finally
        {
            EmployeeCode = "";
            OnPropertyChanged(nameof(IsManager));
        }
    });
}
