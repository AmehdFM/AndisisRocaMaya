using System.Windows;
using System.Windows.Controls;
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
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        viewModel.EmployeeAccessCode = EmployeeCodeBox.Password;
        EmployeeCodeBox.Clear();
        await viewModel.ChangeEmployeeCodeAsync();
    }

    /* Actualiza código supervisor de autorización. */
    private async void SaveAuthorizationCode_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SettingsViewModel { IsBusy: false } viewModel) return;
        viewModel.AuthorizationCode = AuthorizationCodeBox.Password;
        AuthorizationCodeBox.Clear();
        await viewModel.ChangeAuthorizationCodeAsync();
    }
}
