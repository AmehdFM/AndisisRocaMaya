using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.Services;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CustomerEditForm : UserControl
{
    private bool _confirm;
    public event EventHandler? Saved;
    public event EventHandler? Cancelled;

    public CustomerEditForm()
    {
        InitializeComponent();
        DataObject.AddPastingHandler(PhoneBox, Digits_Pasting);
        DataObject.AddPastingHandler(IdentificationBox, Digits_Pasting);
        NameBox.TextChanged += (_, _) => NameFeedback.ErrorMessage = null;
        PhoneBox.TextChanged += (_, _) => PhoneFeedback.ErrorMessage = CustomerFields.PhoneError(PhoneBox.Text);
        IdentificationBox.TextChanged += (_, _) => IdentificationFeedback.ErrorMessage = IdentificationBox.Text.Length == 0
            ? null : CustomerFields.IdentificationError(IdentificationBox.Text, CompanyCheckBox.IsChecked == true);
    }

    public void Prepare(CustomersViewModel viewModel, bool readOnly = false, bool confirm = false)
    {
        _confirm = confirm;
        DataContext = viewModel;
        NameFeedback.ErrorMessage = PhoneFeedback.ErrorMessage = IdentificationFeedback.ErrorMessage = null;
        TitleText.Text = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : readOnly ? "Cliente" : "Editar cliente";
        PrimaryButton.Content = viewModel.EditedCustomer.ClienteID == 0 ? "Crear cliente" : "Guardar cliente";
        CompanyCheckBox.IsChecked = viewModel.EditedCustomer.TipoCliente == TipoCliente.Empresa;
        IdentificationBox.MaxLength = CustomerFields.IdentificationLimit(CompanyCheckBox.IsChecked == true);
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
        if (DataContext is not CustomersViewModel { IsBusy: false } viewModel || !FormRoot.BindingGroup.CommitEdit()) return;
        var isCompany = CompanyCheckBox.IsChecked == true;
        NameFeedback.ErrorMessage = CustomerFields.NameError(NameBox.Text, isCompany);
        PhoneFeedback.ErrorMessage = CustomerFields.PhoneError(PhoneBox.Text);
        IdentificationFeedback.ErrorMessage = CustomerFields.IdentificationError(IdentificationBox.Text, isCompany);

        if (NameFeedback.ErrorMessage is not null || PhoneFeedback.ErrorMessage is not null ||
            IdentificationFeedback.ErrorMessage is not null) return;

        if (_confirm && !ConfirmationWindow.Ask(Window.GetWindow(this), "Guardar cliente",
            "¿Deseas guardar los datos de este cliente?", "Guardar")) return;
        await viewModel.SaveAsync();
        if (viewModel.LastOperationSucceeded) Saved?.Invoke(this, EventArgs.Empty);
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
        Cancelled?.Invoke(this, EventArgs.Empty);
    }
}
