using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class SuppliersView : UserControl
{
    public event EventHandler<Proveedor>? HistoryRequested;
    public event EventHandler? SupplierSaved;

    private void History_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is SuppliersViewModel { IsManager: true, IsBusy: false } &&
            sender is Button { Tag: Proveedor supplier })
            HistoryRequested?.Invoke(this, supplier);
    }

    public SuppliersView() => InitializeComponent();

    private void CreateSupplier_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SuppliersViewModel { IsManager: true, IsBusy: false } viewModel) return;
        SupplierSavedCard.Clear();
        viewModel.New();
        if (new SupplierEditWindow(viewModel) { Owner = Window.GetWindow(this) }.ShowDialog() == true)
            ShowSavedSupplier(viewModel);
    }

    private async void SaveSupplier_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not SuppliersViewModel { IsManager: true, IsBusy: false, SelectedSupplier: not null } viewModel || !FieldFeedback.ValidateAll(this)) return;
        await viewModel.SaveAsync();
        if (viewModel.LastOperationSucceeded) ShowSavedSupplier(viewModel);
    }

    private void ShowSavedSupplier(SuppliersViewModel viewModel)
    {
        SupplierSavedCard.Show(viewModel.SaveConfirmation);
        SupplierSaved?.Invoke(this, EventArgs.Empty);
    }
}
