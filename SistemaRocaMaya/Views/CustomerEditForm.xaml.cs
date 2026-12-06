using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CustomerEditForm : UserControl
{
    public event EventHandler? Saved;
    public event EventHandler? Cancelled;

    public CustomerEditForm() => InitializeComponent();

    public void Prepare(CustomersViewModel viewModel, bool readOnly = false)
    {
        DataContext = viewModel;
        NameFeedback.ErrorMessage = PhoneFeedback.ErrorMessage = IdentificationFeedback.ErrorMessage = null;
        TitleText.Text = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : readOnly ? "Cliente" : "Editar cliente";
        PrimaryButton.Content = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : "Guardar cliente";
        CompanyCheckBox.IsChecked = viewModel.EditedCustomer.TipoCliente == TipoCliente.Empresa;
        SetIdentificationRule(viewModel);
        if (readOnly)
        {
            DetailsPanel.IsEnabled = false;
            PrimaryButton.Visibility = Visibility.Collapsed;
            CancelButton.Content = "Cerrar";
        }
    }

    internal string Title => TitleText.Text;

    internal void FocusName() => NameBox.Focus();

    /* Conserva los datos existentes para personas y empresas en los mismos campos. */
    private void Company_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel viewModel) return;
        var isCompany = CompanyCheckBox.IsChecked == true;
        viewModel.EditedCustomer.TipoCliente = isCompany ? TipoCliente.Empresa : TipoCliente.Persona;
        SetIdentificationRule(viewModel);
        if (IdentificationBox.Text.Length > 0) IdentificationFeedback.Validate();
    }

    private void SetIdentificationRule(CustomersViewModel viewModel)
    {
        var isCompany = CompanyCheckBox.IsChecked == true;
        NameLabel.Text = isCompany ? "Razón social" : "Nombre completo";
        IdentificationLabel.Text = isCompany ? "RTN" : viewModel.IsManager ? "Identidad" : "Identidad (opcional)";
        IdentificationFeedback.Rule = isCompany ? FieldRule.RequiredRtn :
            viewModel.IsManager ? FieldRule.RequiredIdentity : FieldRule.Identity;
    }

    /* Valida formulario y guarda cambios. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel { IsBusy: false } viewModel ||
            !FieldFeedback.ValidateAll(FormRoot) || !FormRoot.BindingGroup.CommitEdit()) return;

        var customer = viewModel.EditedCustomer;
        if (customer.ClienteID != 0)
        {
            if (viewModel.SelectedCustomer is { } original && EditableValues(customer) == EditableValues(original))
            {
                Cancelled?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (!ConfirmationWindow.AskWarning(Window.GetWindow(this), "Cambios en el cliente",
                    "Editar los datos del cliente puede generar diferencias con los registros de ventas, créditos o abonos.",
                    "Guardar cambios")) return;
        }

        await viewModel.SaveAsync();
        if (viewModel.LastOperationSucceeded) Saved?.Invoke(this, EventArgs.Empty);
    }

    private static (TipoCliente? Type, string? Name, string Identity, string Phone) EditableValues(Cliente customer) =>
        (customer.TipoCliente, customer.Nombre?.Trim(), customer.Identificacion ?? "", customer.Telefono ?? "");

    /* Cancela diálogo según disponibilidad operativa. */
    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Cancelled?.Invoke(this, EventArgs.Empty);
    }
}
