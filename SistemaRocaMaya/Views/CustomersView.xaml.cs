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
        CustomerEditor.FocusName();
    }

    private void Customer_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(sender, e.Source) || DataContext is not CustomersViewModel { IsManager: true } viewModel) return;
        if (CustomerList.SelectedItem is not Cliente customer)
            CustomerEditor.Visibility = Visibility.Collapsed;
        else if (!viewModel.IsBusy)
        {
            viewModel.Edit(customer);
            ShowEditor(viewModel);
        }
    }

    private void ShowEditor(CustomersViewModel viewModel)
    {
        CustomerEditor.Prepare(viewModel);
        CustomerEditor.Visibility = Visibility.Visible;
    }

    private void CustomerEditor_Saved(object? sender, EventArgs e)
    {
        CloseEditor();
        if (DataContext is CustomersViewModel viewModel) ShowSavedToast(viewModel);
    }

    private void CustomerEditor_Cancelled(object? sender, EventArgs e) => CloseEditor();

    private void CloseEditor()
    {
        CustomerList.SetCurrentValue(ListBox.SelectedItemProperty, null);
        CustomerEditor.Visibility = Visibility.Collapsed;
    }

    private void ShowSavedToast(CustomersViewModel viewModel)
    {
        Status.Visibility = Visibility.Collapsed;
        CustomerSavedToast.Show(viewModel.StatusMessage);
    }
}
