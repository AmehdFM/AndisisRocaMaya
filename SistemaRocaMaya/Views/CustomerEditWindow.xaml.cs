using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using SistemaRocaMaya.Assets;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CustomerEditWindow : Window
{
    private readonly ViewModelBase _viewModel;

    public CustomerEditWindow(CustomersViewModel viewModel, bool readOnly = false, bool confirm = false)
    {
        InitializeComponent();
        _viewModel = viewModel;
        var size = RocaMayaTokens.Dialog.Sizes.MD;
        Width = size[0];
        Height = size[1];
        Title = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : "Cliente";
        Editor.Prepare(viewModel, readOnly, confirm);
        if (!readOnly) Loaded += (_, _) => Editor.FocusName();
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
