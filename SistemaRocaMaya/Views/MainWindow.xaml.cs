using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Automation;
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
    private bool _passwordVisible;

    private string ManagerPassword => _passwordVisible ? VisiblePasswordInput.Text : PasswordInput.Password;

    /* Inicializa autenticación y preparación automática. */
    public MainWindow()
    {
        InitializeComponent();
        EmployeeCodeInput.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
        DataObject.AddPastingHandler(EmployeeCodeInput, EmployeeCodeInput_Pasting);
        _viewModel = _factory.CreateLoginViewModel();
        DataContext = _viewModel;
        Loaded += (_, _) => EmployeeCodeInput.Focus();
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
            _viewModel.Password = ManagerPassword;
            await _viewModel.SignInAsync();
        }
        else
        {
            var code = EmployeeCodeInput.Text;
            if (code.Length == 0)
            {
                EmployeeCodeFeedback.ErrorMessage = "Ingresa tu código de empleado.";
                EmployeeCodeInput.Focus();
                return;
            }

            _viewModel.EmployeeCode = code;
            EmployeeCodeInput.Clear();
            await _viewModel.SignInEmployeeAsync();
            if (!_viewModel.IsAuthenticated && string.IsNullOrEmpty(_viewModel.StatusMessage))
                EmployeeCodeFeedback.ErrorMessage = "El código de empleado no es válido.";
        }

        if (_viewModel.IsAuthenticated) OpenShell();
        else if (_managerMode)
        {
            if (_viewModel.UsernameError is not null) UsernameBox.Focus();
            else FocusManagerPassword();
        }
        else EmployeeCodeInput.Focus();
    }

    private void SwitchMode_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy) return;

        _managerMode = !_managerMode;
        PasswordInput.Clear();
        VisiblePasswordInput.Clear();
        SetPasswordVisibility(false);
        _viewModel.UsernameError = null;
        _viewModel.PasswordError = null;
        EmployeeCodeInput.Clear();
        EmployeeCodeFeedback.ErrorMessage = "";
        AccessHelp.Visibility = Visibility.Collapsed;
        if (_viewModel.IsDatabaseReady) _viewModel.StatusMessage = "";
        ManagerFields.Visibility = _managerMode ? Visibility.Visible : Visibility.Collapsed;
        SecretLabel.Text = _managerMode ? "Contraseña" : "Código de empleado";
        SwitchModeLabel.Text = _managerMode ? "Entrar como empleado" : "Entrar como gerente";
        ManagerHelpLink.Visibility = _managerMode ? Visibility.Visible : Visibility.Collapsed;
        ManagerPasswordFeedback.Visibility = ManagerFields.Visibility;
        EmployeeCodeFeedback.Visibility = _managerMode ? Visibility.Collapsed : Visibility.Visible;

        if (_managerMode) UsernameBox.Focus();
        else EmployeeCodeInput.Focus();
    }

    private void UsernameBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;

        e.Handled = true;
        FocusManagerPassword();
    }

    private void UsernameBox_TextChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is not LoginViewModel model) return;
        model.UsernameError = ManagerCredentials.HasValidUsernameCharacters(UsernameBox.Text)
            ? null : "El usuario solo admite letras, números, guion, guion bajo y punto.";
    }

    private void ManagerPassword_Changed(object sender, RoutedEventArgs e)
    {
        if (!_managerMode || DataContext is not LoginViewModel model) return;
        var password = ManagerPassword;
        model.PasswordError = password.Length == 0 ? null : ManagerCredentials.PasswordError(password);
    }

    private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy) return;
        SetPasswordVisibility(!_passwordVisible);
        FocusManagerPassword();
    }

    private void SetPasswordVisibility(bool isVisible)
    {
        if (_passwordVisible == isVisible) return;

        var password = ManagerPassword;
        _passwordVisible = isVisible;
        if (isVisible)
        {
            VisiblePasswordInput.Text = password;
            VisiblePasswordInput.CaretIndex = password.Length;
            PasswordInput.Clear();
        }
        else
        {
            PasswordInput.Password = password;
            VisiblePasswordInput.Clear();
        }

        PasswordInput.Visibility = isVisible ? Visibility.Collapsed : Visibility.Visible;
        VisiblePasswordInput.Visibility = isVisible ? Visibility.Visible : Visibility.Collapsed;
        PasswordEyeSlash.Visibility = VisiblePasswordInput.Visibility;
        var label = isVisible ? "Ocultar contraseña" : "Mostrar contraseña";
        PasswordVisibilityButton.ToolTip = label;
        AutomationProperties.SetName(PasswordVisibilityButton, label);
    }

    private void FocusManagerPassword()
    {
        if (_passwordVisible) VisiblePasswordInput.Focus();
        else PasswordInput.Focus();
    }

    private void EmployeeCodeInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (AutenticacionService.ContainsOnlyEmployeeCodeDigits(e.Text)) return;

        e.Handled = true;
        EmployeeCodeFeedback.ErrorMessage = "El código solo admite números.";
    }

    private void EmployeeCodeInput_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is string text &&
            AutenticacionService.ContainsOnlyEmployeeCodeDigits(text)) return;

        e.CancelCommand();
        EmployeeCodeFeedback.ErrorMessage = "El código solo admite números.";
    }

    private void EmployeeCodeInput_TextChanged(object sender, RoutedEventArgs e)
    {
        EmployeeCodeFeedback.ErrorMessage = "";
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
