using System.ComponentModel;
using System.Windows;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CashSessionWindow : Window
{
    private bool _openingInProgress;

    public decimal TotalAmount { get; private set; }

    public CashSessionWindow(bool isClosing, decimal expectedAmount = 0m)
    {
        InitializeComponent();
        var count = new CashCountViewModel(isClosing, expectedAmount);
        DataContext = count;
        CountForm.CancelButton.IsCancel = true;
        CountForm.Confirmed += (_, _) => Confirm(count.TotalAmount);
        CountForm.Cancelled += (_, _) => DialogResult = false;
    }

    internal CashSessionWindow(PosViewModel pos, decimal available)
    {
        InitializeComponent();
        var amountForm = new CashAmountForm();
        amountForm.SetOpeningLimit(available);
        amountForm.CancelButton.IsCancel = true;
        amountForm.ConfirmButton.IsDefault = true;
        amountForm.Confirmed += async amount =>
        {
            if (_openingInProgress) return;
            _openingInProgress = true;
            amountForm.IsEnabled = false;
            try
            {
                pos.OpeningAmount = amount;
                await pos.OpenCashAsync();
            }
            finally
            {
                _openingInProgress = false;
                amountForm.IsEnabled = true;
            }

            if (pos.LastOperationSucceeded)
            {
                Confirm(amount);
                return;
            }
            if (pos.OpeningLimitAfterRejection is decimal currentLimit) amountForm.SetOpeningLimit(currentLimit);
            amountForm.ShowOpeningError(pos.StatusMessage);
        };
        amountForm.Cancelled += (_, _) => DialogResult = false;
        Content = amountForm;
        ClearValue(HeightProperty);
        SizeToContent = SizeToContent.Height;
        Loaded += (_, _) => amountForm.AmountBox.Focus();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_openingInProgress) e.Cancel = true;
        base.OnClosing(e);
    }

    private void Confirm(decimal amount)
    {
        TotalAmount = amount;
        DialogResult = true;
    }
}
