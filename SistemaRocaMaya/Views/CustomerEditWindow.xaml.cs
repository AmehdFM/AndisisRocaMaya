using System.ComponentModel;
using System.Windows;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Presenta formularios para consultar clientes y guardar sus datos editados.
Atributos:
- _viewModel: Conserva estado del cliente editado.
Métodos:
- CustomerEditWindow: Inicializa formulario según permisos recibidos.
- Create_Click: Valida formulario y guarda cambios.
- Cancel_Click: Cancela diálogo según disponibilidad operativa.
- OnClosing: Bloquea cierre durante operaciones pendientes.
*/
public partial class CustomerEditWindow : Window
{
    private readonly CustomersViewModel _viewModel;

    /* Inicializa formulario según permisos recibidos. */
    public CustomerEditWindow(CustomersViewModel viewModel, bool readOnly = false)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
        TitleText.Text = viewModel.EditedCustomer.ClienteID == 0 ? "Nuevo cliente" : "Cliente";
        PrimaryButton.Content = "Guardar cliente";
        if (readOnly)
        {
            DetailsPanel.IsEnabled = false;
            PrimaryButton.Visibility = Visibility.Collapsed;
            CancelButton.Content = "Cerrar";
        }
    }

    /* Valida formulario y guarda cambios. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !FormRoot.BindingGroup.CommitEdit()) return;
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
