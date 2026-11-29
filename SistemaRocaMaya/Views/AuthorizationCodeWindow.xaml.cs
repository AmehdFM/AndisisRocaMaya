using System.Windows;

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
    public string AuthorizationCode { get; private set; } = "";

    /* Inicializa solicitud del código supervisor. */
    public AuthorizationCodeWindow(string operation)
    {
        InitializeComponent();
        OperationText.Text = $"Ingresa el código del supervisor para {operation}.";
        Loaded += (_, _) => CodeBox.Focus();
    }

    /* Captura código requerido para autorización. */
    private void Authorize_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CodeBox.Password))
        {
            ErrorText.Text = "Ingresa el código de autorización.";
            ErrorText.Visibility = Visibility.Visible;
            return;
        }
        AuthorizationCode = CodeBox.Password;
        CodeBox.Clear();
        DialogResult = true;
    }

    /* Cancela diálogo sin confirmar datos. */
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
