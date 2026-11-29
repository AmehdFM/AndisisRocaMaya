using System.ComponentModel;
using System.Windows;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Prepara datos y autentica usuarios antes de abrir el sistema.
Atributos:
- _factory: Conserva fábrica de servicios compartidos.
- _viewModel: Conserva estado del acceso inicial.
- _transferred: Indica transferencia hacia ventana principal.
Métodos:
- MainWindow: Inicializa autenticación y preparación automática.
- InitializeDatabase_Click: Prepara base y actualiza disponibilidad.
- SignIn_Click: Autentica usuario mediante contraseña ingresada.
- EmployeeSignIn_Click: Autentica empleado mediante código ingresado.
- OpenShell: Abre ventana principal tras autenticación.
- OnClosing: Bloquea cierre durante operaciones pendientes.
- OnClosed: Libera recursos sin transferencia realizada.
*/
public partial class MainWindow : Window
{
    private readonly ApplicationFactory _factory = new();
    private readonly LoginViewModel _viewModel;
    private bool _transferred;

    /* Inicializa autenticación y preparación automática. */
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = _factory.CreateLoginViewModel();
        DataContext = _viewModel;
        Loaded += InitializeDatabase_Click;
    }

    /* Prepara base y actualiza disponibilidad. */
    private async void InitializeDatabase_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || _viewModel.IsDatabaseReady) return;
        _viewModel.IsBusy = true;
        _viewModel.StatusMessage = "Preparando la base de datos…";
        try
        {
            await _factory.InitializeDatabaseAsync();
            _viewModel.IsDatabaseReady = true;
            _viewModel.StatusMessage = "";
        }
        catch (Exception exception)
        {
            _viewModel.StatusMessage = $"No se pudo preparar la base de datos. {exception.Message}";
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    /* Autentica usuario mediante contraseña ingresada. */
    private async void SignIn_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !_viewModel.IsDatabaseReady) return;
        _viewModel.Password = PasswordInput.Password;
        PasswordInput.Clear();
        await _viewModel.SignInAsync();
        OpenShell();
    }

    /* Autentica empleado mediante código ingresado. */
    private async void EmployeeSignIn_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !_viewModel.IsDatabaseReady) return;
        _viewModel.EmployeeCode = PasswordInput.Password;
        PasswordInput.Clear();
        await _viewModel.SignInEmployeeAsync();
        OpenShell();
    }

    /* Abre ventana principal tras autenticación. */
    private void OpenShell()
    {
        if (!_viewModel.IsAuthenticated) return;
        var shell = new ShellWindow(_factory);
        shell.Show();
        _transferred = true;
        Close();
    }

    /* Bloquea cierre durante operaciones pendientes. */
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }

    /* Libera recursos sin transferencia realizada. */
    protected override void OnClosed(EventArgs e)
    {
        if (!_transferred) _factory.Dispose();
        base.OnClosed(e);
    }
}
