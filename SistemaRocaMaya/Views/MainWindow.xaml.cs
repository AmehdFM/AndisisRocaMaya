using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SistemaRocaMaya.Factories;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Prepara datos y autentica usuarios antes de abrir el sistema.
Atributos:
- _factory: Conserva fábrica de servicios compartidos.
- _viewModel: Conserva estado del acceso inicial.
- _transferred: Indica transferencia hacia ventana principal.
- _managerMode: Indica si está activo el acceso de gerencia.
Métodos:
- MainWindow: Inicializa autenticación y preparación automática.
- InitializeDatabase_Click: Prepara base y actualiza disponibilidad.
- SignIn_Click: Autentica según el modo de acceso seleccionado.
- SwitchMode_Click: Alterna entre acceso de empleado y de gerencia.
- OpenShell: Abre ventana principal tras autenticación.
- OnClosing: Bloquea cierre durante operaciones pendientes.
- OnClosed: Libera recursos sin transferencia realizada.
*/
public partial class MainWindow : Window
{
    private readonly ApplicationFactory _factory = new();
    private readonly LoginViewModel _viewModel;
    private bool _transferred;
    private bool _managerMode;

    /* Inicializa autenticación y preparación automática. */
    public MainWindow()
    {
        InitializeComponent();
        PasswordInput.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
        _viewModel = _factory.CreateLoginViewModel();
        DataContext = _viewModel;
        Loaded += (_, _) => PasswordInput.Focus();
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

    private async void SignIn_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !_viewModel.IsDatabaseReady) return;

        if (_managerMode)
        {
            _viewModel.Password = PasswordInput.Password;
            PasswordInput.Clear();
            await _viewModel.SignInAsync();
        }
        else
        {
            var code = PasswordInput.Password;
            if (!AutenticacionService.ContainsOnlyEmployeeCodeDigits(code)) return;
            if (code.Length == 0)
            {
                ShowEmployeeCodeError("Ingresa tu código de empleado.");
                PasswordInput.Focus();
                return;
            }

            _viewModel.EmployeeCode = code;
            PasswordInput.Clear();
            await _viewModel.SignInEmployeeAsync();
            if (!_viewModel.IsAuthenticated && string.IsNullOrEmpty(_viewModel.StatusMessage))
                ShowEmployeeCodeError("El código de empleado no es válido.");
        }

        if (_viewModel.IsAuthenticated) OpenShell();
        else PasswordInput.Focus();
    }

    private void SwitchMode_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy) return;

        _managerMode = !_managerMode;
        PasswordInput.Clear();
        ShowEmployeeCodeError("");
        AccessHelp.Visibility = Visibility.Collapsed;
        if (_viewModel.IsDatabaseReady) _viewModel.StatusMessage = "";
        ManagerFields.Visibility = _managerMode ? Visibility.Visible : Visibility.Collapsed;
        SecretLabel.Text = _managerMode ? "Contraseña" : "Código de empleado";
        SwitchModeLabel.Text = _managerMode ? "Entrar como empleado" : "Entrar como gerente";
        ManagerHelpLink.Visibility = _managerMode ? Visibility.Visible : Visibility.Collapsed;
        PasswordInput.MaxLength = _managerMode ? 0 : AutenticacionService.MaxEmployeeCodeLength;

        if (_managerMode) UsernameBox.Focus();
        else PasswordInput.Focus();
    }

    private void UsernameBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;

        e.Handled = true;
        PasswordInput.Focus();
    }

    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_managerMode) return;

        var hasInvalidCharacter = !AutenticacionService.ContainsOnlyEmployeeCodeDigits(PasswordInput.Password);
        ShowEmployeeCodeError(hasInvalidCharacter ? "Ingresa solo números." : "");
    }

    private void ShowEmployeeCodeError(string message)
    {
        EmployeeCodeError.Text = message;
        EmployeeCodeError.Visibility = message.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        if (message.Length == 0)
            PasswordInput.ClearValue(BorderBrushProperty);
        else
            PasswordInput.BorderBrush = (Brush)FindResource("RocaMayaDangerBrush");
    }

    private void ShowAccessHelp_Click(object sender, RoutedEventArgs e)
    {
        AccessHelp.Text = "Solicita ayuda a la persona administradora del sistema para recuperar el acceso.";
        AccessHelp.Visibility = Visibility.Visible;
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
