using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

/*
Presenta formularios para consultar clientes y guardar sus datos editados.
Atributos:
- _viewModel: Conserva estado del cliente editado.
Métodos:
- CustomerEditWindow: Inicializa formulario según permisos recibidos.
- Company_Changed: Ajusta el tipo de cliente y las etiquetas de sus datos.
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
        PrimaryButton.Content = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : "Guardar cliente";
        CompanyCheckBox.IsChecked = viewModel.EditedCustomer.TipoCliente == TipoCliente.Empresa;
        IdentificationBox.MaxLength = CustomerFields.IdentificationLimit(CompanyCheckBox.IsChecked == true);
        DataObject.AddPastingHandler(PhoneBox, Digits_Pasting);
        DataObject.AddPastingHandler(IdentificationBox, Digits_Pasting);
        NameBox.TextChanged += (_, _) => NameFeedback.ErrorMessage = null;
        PhoneBox.TextChanged += (_, _) => PhoneFeedback.ErrorMessage = CustomerFields.PhoneError(PhoneBox.Text);
        IdentificationBox.TextChanged += (_, _) => IdentificationFeedback.ErrorMessage = IdentificationBox.Text.Length == 0
            ? null : CustomerFields.IdentificationError(IdentificationBox.Text, CompanyCheckBox.IsChecked == true);
        if (readOnly)
        {
            DetailsPanel.IsEnabled = false;
            PrimaryButton.Visibility = Visibility.Collapsed;
            CancelButton.Content = "Cerrar";
        }
    }

    /* Conserva los datos existentes para personas y empresas en los mismos campos. */
    private void Company_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CustomersViewModel viewModel) return;
        var isCompany = CompanyCheckBox.IsChecked == true;
        viewModel.EditedCustomer.TipoCliente = isCompany ? TipoCliente.Empresa : TipoCliente.Persona;
        NameLabel.Text = isCompany ? "Razón social" : "Nombre completo";
        IdentificationLabel.Text = isCompany ? "RTN" : "Identidad (opcional)";
        IdentificationBox.MaxLength = CustomerFields.IdentificationLimit(isCompany);
        NameFeedback.ErrorMessage = null;
        IdentificationFeedback.ErrorMessage = IdentificationBox.Text.Length == 0
            ? null : CustomerFields.IdentificationError(IdentificationBox.Text, isCompany);
    }

    /* Valida formulario y guarda cambios. */
    private async void Create_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy || !FormRoot.BindingGroup.CommitEdit()) return;
        var isCompany = CompanyCheckBox.IsChecked == true;
        NameFeedback.ErrorMessage = CustomerFields.NameError(NameBox.Text, isCompany);
        PhoneFeedback.ErrorMessage = CustomerFields.PhoneError(PhoneBox.Text);
        IdentificationFeedback.ErrorMessage = CustomerFields.IdentificationError(IdentificationBox.Text, isCompany);

        if (NameFeedback.ErrorMessage is not null || PhoneFeedback.ErrorMessage is not null ||
            IdentificationFeedback.ErrorMessage is not null) return;

        await _viewModel.SaveAsync();
        if (_viewModel.LastOperationSucceeded) DialogResult = true;
    }

    private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = RejectNumericInput((TextBox)sender, e.Text);
    }

    private void Digits_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text ||
            RejectNumericInput((TextBox)sender, text))
            e.CancelCommand();
    }

    private bool RejectNumericInput(TextBox field, string input)
    {
        var isIdentity = field == IdentificationBox;
        var proposed = field.Text.Remove(field.SelectionStart, field.SelectionLength).Insert(field.SelectionStart, input);
        var error = isIdentity
            ? CustomerFields.IdentificationError(proposed, CompanyCheckBox.IsChecked == true)
            : CustomerFields.PhoneError(proposed);
        if (error is null) return false;

        var feedback = isIdentity ? IdentificationFeedback : PhoneFeedback;
        feedback.ErrorMessage = error;
        return true;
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
