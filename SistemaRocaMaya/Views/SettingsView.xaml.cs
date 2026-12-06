using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Transfiere credenciales desde controles protegidos para actualizar accesos del sistema.
Atributos:
Ninguno.
Métodos:
- SettingsView: Inicializa componentes visuales de configuración.
- ClearPassword_Click: Vacía control de contraseña actual.
- SaveUser_Click: Transfiere contraseña y guarda usuario.
- ChangePassword_Click: Transfiere contraseña y solicita actualización.
- SaveEmployeeCode_Click: Actualiza código de acceso laboral.
- SaveAuthorizationCode_Click: Actualiza código supervisor de autorización.
*/
public partial class SettingsView : UserControl
{
    /* Inicializa componentes visuales de configuración. */
    public SettingsView()
    {
        InitializeComponent();
        EmployeeCodeBox.MaxLength = AuthorizationCodeBox.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
        DataObject.AddPastingHandler(EmployeeCodeBox, Code_Pasting);
        DataObject.AddPastingHandler(AuthorizationCodeBox, Code_Pasting);
    }

    /* Vacía control de contraseña actual. */
    private void ClearPassword_Click(object sender, RoutedEventArgs e) => UserPasswordBox.Clear();

    /* Transfiere contraseña y guarda usuario. */
    private async void SaveUser_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        viewModel.Password = UserPasswordBox.Password;
        UserPasswordBox.Clear();
        await viewModel.SaveUserAsync();
    }

    /* Transfiere contraseña y solicita actualización. */
    private async void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        viewModel.Password = UserPasswordBox.Password;
        UserPasswordBox.Clear();
        await viewModel.ChangePasswordAsync();
    }

    /* Actualiza código de acceso laboral. */
    private async void SaveEmployeeCode_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel || !TryReadCode(EmployeeCodeBox, out var code)) return;
        viewModel.EmployeeAccessCode = code;
        EmployeeCodeBox.Clear();
        await viewModel.ChangeEmployeeCodeAsync();
    }

    /* Actualiza código supervisor de autorización. */
    private async void SaveAuthorizationCode_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel || !TryReadCode(AuthorizationCodeBox, out var code)) return;
        viewModel.AuthorizationCode = code;
        AuthorizationCodeBox.Clear();
        await viewModel.ChangeAuthorizationCodeAsync();
    }

    private bool TryReadCode(PasswordBox box, out string code)
    {
        code = box.Password;
        if (AutenticacionService.IsValidNumericCode(code)) return true;
        CodeFeedback(box).ErrorMessage = $"Ingresa un código de 1 a {box.MaxLength} dígitos.";
        box.Focus();
        return false;
    }

    private void Code_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        if (AutenticacionService.ContainsOnlyEmployeeCodeDigits(e.Text)) return;
        e.Handled = true;
        CodeFeedback(sender).ErrorMessage = "El código solo admite números.";
    }

    private void Code_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is string text && AutenticacionService.IsValidNumericCode(text)) return;
        e.CancelCommand();
        CodeFeedback(sender).ErrorMessage = $"Pega un código de 1 a {AutenticacionService.MaxEmployeeCodeLength} dígitos.";
    }

    private void Code_PasswordChanged(object sender, RoutedEventArgs e) => CodeFeedback(sender).ErrorMessage = null;

    private FieldFeedback CodeFeedback(object sender) => sender == EmployeeCodeBox ? EmployeeCodeFeedback : AuthorizationCodeFeedback;
}
