using System.ComponentModel;
using System.Windows;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Presenta formularios para guardar proveedores y controlar cierres durante operaciones.
Atributos:
- _viewModel: Conserva estado del proveedor editado.
Métodos:
- SupplierEditWindow: Inicializa formulario con proveedores recibidos.
- Create_Click: Valida formulario y guarda cambios.
- Cancel_Click: Cancela diálogo según disponibilidad operativa.
- OnClosing: Bloquea cierre durante operaciones pendientes.
*/
public partial class SupplierEditWindow : Window
{
    private readonly SuppliersViewModel _viewModel;

    /* Inicializa formulario con proveedores recibidos. */
    public SupplierEditWindow(SuppliersViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    /* Valida formulario y guarda cambios. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !FieldFeedback.ValidateAll(FormRoot) || !FormRoot.BindingGroup.CommitEdit()) return;
        await _viewModel.SaveAsync();
        if (_viewModel.LastOperationSucceeded) DialogResult = true;
    }

    /* Cancela diálogo según disponibilidad operativa. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.IsBusy) DialogResult = false;
    }

    /* Bloquea cierre durante operaciones pendientes. */
    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }
}
