using System.Windows;
using SistemaRocaMaya.Assets;

namespace SistemaRocaMaya.Views;

public partial class ConfirmationWindow : Window
{
    private ConfirmationWindow(string title, string message, string action)
    {
        InitializeComponent();
        DialogLayout.Width = RocaMayaTokens.Dialog.Sizes.SM[0];
        DialogLayout.MinHeight = RocaMayaTokens.Dialog.Sizes.XS[1];
        Title = title;
        Heading.Text = title;
        Message.Text = message;
        ConfirmButton.Content = action;
    }

    internal static bool AskDestructive(Window? owner, string title, string message, string action)
    {
        var dialog = new ConfirmationWindow(title, message, action);
        if (owner is null)
            dialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        else
            dialog.Owner = owner;

        return dialog.ShowDialog() == true;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e) => DialogResult = true;
}
