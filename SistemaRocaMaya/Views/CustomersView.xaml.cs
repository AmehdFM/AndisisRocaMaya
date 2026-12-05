using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CustomersView : UserControl
{
    public CustomersView()
    {
        InitializeComponent();
        Status.TargetUpdated += (_, _) => Status.Visibility = Visibility.Visible;
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsManager: true, IsBusy: false } viewModel) return;

        var draft = Editor.IsVisible ? viewModel.EditedCustomer : null;
        viewModel.New();
        try
        {
            var dialog = new CustomerEditWindow(viewModel, confirm: true) { Owner = Window.GetWindow(this) };
            if (dialog.ShowDialog() == true) ShowSavedStatus(viewModel);
        }
        finally
        {
            if (draft is not null) viewModel.EditedCustomer = draft;
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsManager: true, IsBusy: false } viewModel ||
            sender is not Button { Tag: Cliente customer }) return;
        viewModel.Edit(customer);
        ShowEditor(viewModel);
    }

    private void ShowEditor(CustomersViewModel viewModel)
    {
        Status.Visibility = Visibility.Visible;
        Editor.Prepare(viewModel, confirm: true);
        Editor.Visibility = Visibility.Visible;
    }

    private void Editor_Saved(object? sender, EventArgs e)
    {
        CloseEditor(sender, e);
        if (DataContext is CustomersViewModel viewModel)
            ShowSavedStatus(viewModel);
    }

    private void ShowSavedStatus(CustomersViewModel viewModel)
    {
        Status.Visibility = Visibility.Collapsed;
        CustomerSavedToast.Show(viewModel.StatusMessage);
    }

    private void CloseEditor(object? sender, EventArgs e) => Editor.Visibility = Visibility.Collapsed;
}
