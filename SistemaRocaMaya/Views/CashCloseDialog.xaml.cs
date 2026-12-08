using System.ComponentModel;
using System.Windows;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CashCloseDialog : Window
{
    private readonly CashCloseViewModel _viewModel;

    private CashCloseDialog(CashCloseViewModel viewModel)
    {
        _viewModel = viewModel;
        InitializeComponent();
        DataContext = _viewModel;
        Loaded += (_, _) => CountedBox.Focus();
    }

    internal static async Task<bool> ShowAsync(Window owner, PosViewModel pos)
    {
        if (await pos.PrepareCashCloseAsync() is not { } model) return false;
        return new CashCloseDialog(model) { Owner = owner }.ShowDialog() == true;
    }

    private void Audit_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.CanAudit) return;
        var authorization = new AuthorizationCodeWindow("auditar movimientos del turno", _viewModel.UnlockAuditAsync, hideCode: true)
        {
            Owner = this
        };
        if (authorization.ShowDialog() == true)
            AuditPanel.BringIntoView();
    }

    private async void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.IsBusy) return;
        if (!CountedFeedback.Validate() || CountedFeedback.ReadAmount() is not decimal amount)
        {
            CountedBox.Focus();
            return;
        }

        if (await _viewModel.ConfirmAsync(amount)) DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.IsBusy) DialogResult = false;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_viewModel.IsBusy) e.Cancel = true;
        base.OnClosing(e);
    }
}
