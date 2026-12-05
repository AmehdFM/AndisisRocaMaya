using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Views;

/*
Coordina selecciones crediticias y registra abonos mediante diálogos de autorización.
Atributos:
Ninguno.
Métodos:
- CreditsView: Inicializa componentes visuales de créditos.
- Customer_SelectionChanged: Carga créditos del cliente seleccionado.
- Credit_SelectionChanged: Carga abonos del crédito seleccionado.
- ShowCustomers_Click: Restablece selección para mostrar clientes.
- RecordPayment_Click: Solicita autorización y registra abono.
*/
public partial class CreditsView : UserControl
{
    /* Inicializa componentes visuales de créditos. */
    public CreditsView()
    {
        InitializeComponent();
    }

    /* Carga créditos del cliente seleccionado. */
    private async void Customer_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is CreditsViewModel { IsBusy: false, SelectedCustomer: not null } viewModel)
            await viewModel.LoadCustomerCreditsAsync();
    }

    /* Carga abonos del crédito seleccionado. */
    private async void Credit_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is CreditsViewModel { IsBusy: false, SelectedCredit: not null } viewModel)
            await viewModel.LoadPaymentsAsync();
    }

    /* Restablece selección para mostrar clientes. */
    private void ShowCustomers_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CreditsViewModel { IsBusy: false } viewModel)
            viewModel.SelectedCustomer = null;
    }

    /* Solicita autorización y registra abono. */
    private async void RecordPayment_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CreditsViewModel { IsBusy: false, SelectedCustomer: { } customer } viewModel)
            return;

        var credit = sender is Button { DataContext: VentaCreditoSesion sale }
            ? sale.Credito : viewModel.SelectedCredit;
        if (credit is null || credit.ClienteID != customer.ClienteID) return;
        viewModel.SelectedCredit = credit;

        var dialog = new CreditPaymentWindow(customer.Nombre ?? "", (credit.SaldoCapital ?? 0m) + (credit.SaldoInteres ?? 0m))
        {
            Owner = Window.GetWindow(this)
        };
        if (dialog.ShowDialog() != true) return;
        viewModel.AuthorizationCode = "";
        if (!viewModel.CanReceivePaymentWithoutAuthorization)
        {
            var authorization = new AuthorizationCodeWindow("Registrar abono") { Owner = Window.GetWindow(this) };
            if (authorization.ShowDialog() != true) return;
            viewModel.AuthorizationCode = authorization.AuthorizationCode;
        }
        viewModel.PaymentAmount = dialog.PaymentAmount;
        await viewModel.RegisterPaymentAsync();
    }
}
