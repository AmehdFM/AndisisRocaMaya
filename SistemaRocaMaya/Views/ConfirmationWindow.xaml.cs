using System.Windows;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Views;

public partial class ConfirmationWindow : Window
{
    private ConfirmationWindow(string title, string message, string action, bool destructive)
    {
        InitializeComponent();
        DialogLayout.Width = RocaMayaTokens.Dialog.Sizes.SM[0];
        DialogLayout.MinHeight = RocaMayaTokens.Dialog.Sizes.XS[1];
        Title = title;
        Heading.Text = title;
        Message.Text = message;
        ConfirmButton.Content = action;
        ConfirmButton.Style = (Style)FindResource(destructive ? "ModalDangerButton" : "ModalPrimaryButton");
    }

    internal static bool Ask(Window? owner, string title, string message, string action, bool destructive = false)
    {
        var dialog = new ConfirmationWindow(title, message, action, destructive);
        if (owner is null)
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        else
            dialog.Owner = owner;

        return dialog.ShowDialog() == true;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
