using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CustomerEditWindow : Window
{
    private readonly ViewModelBase _viewModel;

    public CustomerEditWindow(CustomersViewModel viewModel, bool readOnly = false)
    {
        InitializeComponent();
        _viewModel = viewModel;
        Editor.Prepare(viewModel, readOnly);
        Editor.Saved += (_, _) => DialogResult = true;
        Editor.Cancelled += (_, _) => DialogResult = false;
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);
        if (e.Key == Key.Escape && !_viewModel.IsBusy)
        {
            e.Handled = true;
            DialogResult = false;
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }
}
