using System.Windows;
using System.Windows.Controls;
using SistemaRocaMaya.ViewModels;
using SistemaRocaMaya.Services.Resultados;

namespace SistemaRocaMaya.Views;

public partial class CreditsView : UserControl
{
    /* Inicializa componentes visuales de créditos. */
    public CreditsView()
    {
        InitializeComponent();
        Unloaded += (_, _) => (DataContext as CreditsViewModel)?.CancelPendingFilterRefresh();
    }

    /* Carga créditos del cliente seleccionado. */
    private async void Customer_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is CreditsViewModel { IsBusy: false, SelectedCustomer: not null } viewModel)
            await viewModel.LoadCustomerCreditsAsync();
    }

    private async void CreditTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.Source, CreditTabs) || DataContext is not CreditsViewModel viewModel) return;
        if (CreditTabs.SelectedItem != AgingTab)
            viewModel.CancelPendingFilterRefresh();
        else if (viewModel.IsManager && !viewModel.IsBusy)
            await viewModel.LoadAgingAsync();
    }

    private async void AgingDetails_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CreditsViewModel { IsManager: true, IsBusy: false } viewModel ||
            sender is not Button { DataContext: AntiguedadSaldo row }) return;
        CreditTabs.SelectedItem = MovementsTab;
        await viewModel.OpenAgingCustomerAsync(row.ClienteID);
    }

    private void ShowCustomers_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CreditsViewModel { IsManager: true, IsBusy: false } viewModel)
            viewModel.SelectedCustomer = null;
    }

    /* Solicita autorización y registra abono. */
    private async void RecordPayment_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not CreditsViewModel { IsBusy: false, SelectedCustomer: { } customer } viewModel)
            return;

        var credit = (sender as Button)?.DataContext switch
        {
            VentaCreditoSesion sale => sale.Credito,
            FacturaCreditoCliente invoice when viewModel.IsManager => invoice.Credito,
            _ => null
        };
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
