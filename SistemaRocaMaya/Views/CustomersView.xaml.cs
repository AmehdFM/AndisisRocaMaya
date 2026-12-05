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
        viewModel.New();
        ShowEditor(viewModel);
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
        {
            Status.Visibility = Visibility.Collapsed;
            CustomerSavedToast.Show(viewModel.StatusMessage);
        }
    }

    private void CloseEditor(object? sender, EventArgs e) => Editor.Visibility = Visibility.Collapsed;
}
