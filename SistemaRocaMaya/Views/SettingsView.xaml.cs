using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        Unloaded += (_, _) => ResetPasswordEditor();
        EmployeeCodeBox.MaxLength = AuthorizationCodeBox.MaxLength = AutenticacionService.MaxEmployeeCodeLength;
        DataObject.AddPastingHandler(EmployeeCodeBox, Code_Pasting);
        DataObject.AddPastingHandler(AuthorizationCodeBox, Code_Pasting);
    }

    private void StartTour_Click(object sender, RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is ShellWindow shell && sender is Button button)
            shell.StartTour(button);
    }

    private string NewPassword => VisiblePasswordBox.Visibility == Visibility.Visible
        ? VisiblePasswordBox.Text : UserPasswordBox.Password;

    private void ChangePassword_Click(object sender, RoutedEventArgs e)
    {
        PasswordSummary.Visibility = Visibility.Collapsed;
        PasswordEditor.Visibility = Visibility.Visible;
        UserPasswordBox.Focus();
    }

    private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
    {
        var reveal = VisiblePasswordBox.Visibility != Visibility.Visible;
        SetPasswordVisibility(reveal);
        if (reveal) VisiblePasswordBox.Focus();
        else UserPasswordBox.Focus();
    }

    private void SetPasswordVisibility(bool reveal)
    {
        var error = UserPasswordFeedback.ErrorMessage;
        if (reveal)
        {
            VisiblePasswordBox.Text = UserPasswordBox.Password;
            UserPasswordBox.Clear();
        }
        else if (VisiblePasswordBox.Visibility == Visibility.Visible)
        {
            UserPasswordBox.Password = VisiblePasswordBox.Text;
            VisiblePasswordBox.Clear();
        }

        VisiblePasswordBox.Visibility = reveal ? Visibility.Visible : Visibility.Collapsed;
        UserPasswordBox.Visibility = reveal ? Visibility.Collapsed : Visibility.Visible;
        PasswordVisibilityButton.Content = reveal ? "Ocultar" : "Mostrar";
        AutomationProperties.SetName(PasswordVisibilityButton,
            reveal ? "Ocultar nueva contraseña" : "Mostrar nueva contraseña");
        UserPasswordFeedback.ErrorMessage = error;
    }

    private async void ConfirmPassword_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsManager: true, IsBusy: false } viewModel) return;
        var password = NewPassword;
        UserPasswordFeedback.ErrorMessage = string.IsNullOrEmpty(password)
            ? "Ingrese la contraseña." : ManagerCredentials.PasswordError(password);
        if (UserPasswordFeedback.ErrorMessage is not null) return;

        SetPasswordVisibility(reveal: false);
        if (!ConfirmationWindow.AskWarning(Window.GetWindow(this), "Cambiar contraseña",
                "¿Estás seguro de que deseas cambiar la contraseña? Asegúrese de no olvidarla.", "Cambiar contraseña"))
        {
            UserPasswordBox.Focus();
            return;
        }

        UserPasswordBox.Clear();
        await viewModel.ChangePasswordAsync(password);
        if (viewModel.LastOperationSucceeded)
        {
            ResetPasswordEditor();
            ChangePasswordButton.Focus();
        }
        else
        {
            UserPasswordBox.Focus();
        }
    }

    private void CancelPassword_Click(object sender, RoutedEventArgs e)
    {
        ResetPasswordEditor();
        ChangePasswordButton.Focus();
    }

    private void SettingsTab_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (ReferenceEquals(sender, e.Source) && IsLoaded && sender is TabControl tabs && tabs.SelectedItem != UserTab)
            ResetPasswordEditor();
    }

    private void ResetPasswordEditor()
    {
        UserPasswordBox.Clear();
        VisiblePasswordBox.Clear();
        SetPasswordVisibility(reveal: false);
        UserPasswordFeedback.ErrorMessage = null;
        PasswordEditor.Visibility = Visibility.Collapsed;
        PasswordSummary.Visibility = Visibility.Visible;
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
