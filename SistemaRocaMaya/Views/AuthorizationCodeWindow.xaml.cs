using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.Views;

/*
Solicita códigos supervisores para autorizar operaciones restringidas dentro del sistema.
Atributos:
- AuthorizationCode: Conserva código ingresado para autorización.
Métodos:
- AuthorizationCodeWindow: Inicializa solicitud del código supervisor.
- Authorize_Click: Captura código requerido para autorización.
- Cancel_Click: Cancela diálogo sin confirmar datos.
*/
public partial class AuthorizationCodeWindow : Window
{
    private readonly Func<string, Task<bool>>? _validateCode;
    private bool _validating;
    private readonly bool _hideCode;

    public string AuthorizationCode { get; private set; } = "";

    /* Inicializa solicitud del código supervisor. */
    public AuthorizationCodeWindow(string operation, Func<string, Task<bool>>? validateCode = null, bool hideCode = false)
    {
        InitializeComponent();
        _validateCode = validateCode;
        _hideCode = hideCode;
        if (_validateCode is null || hideCode)
        {
            if (hideCode)
            {
                CodeBox.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
                CodeLabel.Text = "Código de Autorización Gerencial";
                System.Windows.Automation.AutomationProperties.SetName(CodeBox, CodeLabel.Text);
                CodeBox.PasswordChanged += (_, _) => CodeFeedback.ErrorMessage = null;
            }
            Loaded += (_, _) => CodeBox.Focus();
        }
        else
        {
            CodeBox.Visibility = Visibility.Collapsed;
            VisibleCodeBox.Visibility = Visibility.Visible;
            VisibleCodeBox.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
            DataObject.AddPastingHandler(VisibleCodeBox, VisibleCodeBox_Pasting);
            Loaded += (_, _) => VisibleCodeBox.Focus();
        }
    }

    private async void Authorize_Click(object sender, RoutedEventArgs e)
    {
        if (_validating) return;
        var code = _validateCode is null || _hideCode ? CodeBox.Password : VisibleCodeBox.Text;
        if (string.IsNullOrWhiteSpace(code))
        {
            CodeFeedback.ErrorMessage = "Ingresa el código de autorización.";
            return;
        }

        if (_validateCode is not null)
        {
            _validating = true;
            FormRoot.IsEnabled = false;
            try
            {
                if (!await _validateCode(code))
                {
                    CodeFeedback.ErrorMessage = "El código de autorización no es válido.";
                    return;
                }
            }
            catch (Exception)
            {
                CodeFeedback.ErrorMessage = "No se pudo verificar el código de autorización.";
                return;
            }
            finally
            {
                _validating = false;
                FormRoot.IsEnabled = true;
                if (_hideCode) CodeBox.Focus();
                else VisibleCodeBox.Focus();
            }
        }

        if (!_hideCode) AuthorizationCode = code;
        CodeBox.Clear();
        VisibleCodeBox.Clear();
        DialogResult = true;
    }

    private void VisibleCodeBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (AutenticacionService.ContainsOnlyEmployeeCodeDigits(e.Text)) return;
        e.Handled = true;
        CodeFeedback.ErrorMessage = "El código solo admite números.";
    }

    private void VisibleCodeBox_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is string text &&
            AutenticacionService.ContainsOnlyEmployeeCodeDigits(text)) return;
        e.CancelCommand();
        CodeFeedback.ErrorMessage = "El código solo admite números.";
    }

    private void VisibleCodeBox_TextChanged(object sender, RoutedEventArgs e) =>
        CodeFeedback.ErrorMessage = null;

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_validating) e.Cancel = true;
        base.OnClosing(e);
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
