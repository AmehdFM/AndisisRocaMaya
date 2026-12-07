using System.Windows;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

public partial class CashSessionWindow : Window
{
    public decimal TotalAmount { get; private set; }

    public CashSessionWindow(bool isClosing, decimal expectedAmount = 0m, bool useManualAmount = false)
    {
        InitializeComponent();
        if (useManualAmount)
        {
            var amountForm = new CashAmountForm();
            if (isClosing) amountForm.ConfigureClosing();
            amountForm.CancelButton.IsCancel = true;
            amountForm.ConfirmButton.IsDefault = true;
            amountForm.Confirmed += Confirm;
            amountForm.Cancelled += (_, _) => DialogResult = false;
            Content = amountForm;
            ClearValue(HeightProperty);
            SizeToContent = SizeToContent.Height;
            Loaded += (_, _) => amountForm.AmountBox.Focus();
            return;
        }

        var count = new CashCountViewModel(isClosing, expectedAmount);
        DataContext = count;
        CountForm.CancelButton.IsCancel = true;
        CountForm.Confirmed += (_, _) => Confirm(count.TotalAmount);
        CountForm.Cancelled += (_, _) => DialogResult = false;
    }

    private void Confirm(decimal amount)
    {
        TotalAmount = amount;
        DialogResult = true;
    }
}
