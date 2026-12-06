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
    private void ClearPassword_Click(object sender, RoutedEventArgs e)
    {
        UserPasswordBox.Clear();
        UserPasswordFeedback.ErrorMessage = UserNameFeedback.ErrorMessage = LoginNameFeedback.ErrorMessage = null;
    }

    /* Transfiere contraseña y guarda usuario. */
    private async void SaveUser_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        var valid = UserNameFeedback.Validate() & LoginNameFeedback.Validate();
        if (viewModel.EditedUser.UsuarioID == 0) valid &= ValidateUserPassword();
        if (!valid) return;
        viewModel.Password = UserPasswordBox.Password;
        UserPasswordBox.Clear();
        await viewModel.SaveUserAsync();
    }

    /* Transfiere contraseña y solicita actualización. */
    private async void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        if (viewModel.EditedUser.UsuarioID == 0 || !ValidateUserPassword()) return;
        viewModel.Password = UserPasswordBox.Password;
        UserPasswordBox.Clear();
        await viewModel.ChangePasswordAsync();
    }

    private bool ValidateUserPassword()
    {
        UserPasswordFeedback.ErrorMessage = string.IsNullOrEmpty(UserPasswordBox.Password)
            ? "Ingrese la contraseña." : ManagerCredentials.PasswordError(UserPasswordBox.Password);
        return UserPasswordFeedback.ErrorMessage is null;
    }

    private void UserPassword_Changed(object sender, RoutedEventArgs e) => UserPasswordFeedback.ErrorMessage = null;

    private async void SaveConfiguration_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        PeriodFeedback.ErrorMessage = viewModel.Configuration.TipoPeriodoContable is null ? "Seleccione un período contable." : null;
        if (!FieldFeedback.ValidateAll(CompanyFields) || PeriodFeedback.ErrorMessage is not null) return;
        await viewModel.SaveConfigurationAsync();
    }

    private void Period_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (sender is ComboBox { SelectedItem: not null, Parent: FieldFeedback field }) field.ErrorMessage = null;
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
