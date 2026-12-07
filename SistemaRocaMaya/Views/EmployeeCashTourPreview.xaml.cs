using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SistemaRocaMaya.Models;
using SistemaRocaMaya.ViewModels;

namespace SistemaRocaMaya.Views;

internal enum EmployeeCashPracticeStep
{
    Open,
    Count,
    Add,
    Quantity,
    Payment,
    Checkout
}

public partial class EmployeeCashTourPreview : UserControl
{
    private int _units = 1;

    public EmployeeCashTourPreview()
    {
        InitializeComponent();
        PracticeSale.ChangePracticeQuantity = ChangeQuantity;
        var count = new CashCountViewModel(isClosing: false, expectedAmount: 0m);
        count.Rows.Single(row => row.Denomination == 100m).QuantityText = "2";
        PracticeCount.DataContext = count;
    }

    internal FrameworkElement ShowStep(EmployeeCashPracticeStep step)
    {
        var isOpen = step >= EmployeeCashPracticeStep.Add;
        var units = step >= EmployeeCashPracticeStep.Quantity ? _units : 0;
        PracticeSale.DataContext = new PracticeSalePresentation(isOpen, units);
        PracticeCountOverlay.Visibility = step == EmployeeCashPracticeStep.Count
            ? Visibility.Visible : Visibility.Collapsed;
        Visibility = Visibility.Visible;
        UpdateLayout();

        return step switch
        {
            EmployeeCashPracticeStep.Open => PracticeSale.OpenCashButton,
            EmployeeCashPracticeStep.Count => PracticeCountFrame,
            EmployeeCashPracticeStep.Add => FindControl(PracticeSale, "AddProductButton") ?? PracticeSale,
            EmployeeCashPracticeStep.Quantity => FindControl(PracticeSale, "CartQuantityBox") ?? PracticeSale,
            EmployeeCashPracticeStep.Payment => PracticeSale.PaymentMethodBox,
            EmployeeCashPracticeStep.Checkout => PracticeSale.CheckoutButton,
            _ => throw new ArgumentOutOfRangeException(nameof(step))
        };
    }

    internal void Reset() => _units = 1;

    private void ChangeQuantity(CartItemViewModel item, int quantity)
    {
        _units = quantity;
        item.Quantity = quantity;
        if (PracticeSale.DataContext is PracticeSalePresentation practice)
            practice.RefreshTotal();
    }

    private static FrameworkElement? FindControl(DependencyObject parent, string name)
    {
        if (parent is FrameworkElement element && element.Name == name) return element;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            if (FindControl(VisualTreeHelper.GetChild(parent, i), name) is { } child) return child;
        }

        return null;
    }

    private sealed class PracticeSalePresentation : ObservableObject
    {
        public bool IsBusy => false;
        public bool IsCashOpen { get; }
        public string CashActionLabel => IsCashOpen ? "Cerrar caja" : "Abrir caja";
        public string StatusMessage => "Ejemplo de práctica";
        public string SearchText { get; set; } = "";
        public string CustomerSearchText { get; set; } = "";
        public Cliente? SelectedCustomer { get; set; }
        public TipoPago SelectedPaymentMethod { get; set; } = TipoPago.Contado;
        public IReadOnlyList<TipoPago> PaymentMethods { get; } = Enum.GetValues<TipoPago>();
        public IReadOnlyList<Producto> FilteredProducts { get; }
        public IReadOnlyList<Cliente> FilteredCustomers { get; } = [];
        public IReadOnlyList<CartItemViewModel> CartItems { get; }
        public string TotalText => $"L {CartItems.Sum(item => item.LineTotal):N2}";

        internal void RefreshTotal() => OnPropertyChanged(nameof(TotalText));

        internal PracticeSalePresentation(bool isOpen, int units)
        {
            // Fixed snapshot of product 2 in the bundled catalog. The tour never queries or changes inventory.
            var product = new Producto
            {
                ProductoID = 2,
                ProductoCodigo = "PROD12260001",
                Nombre = "Gasa estéril 10 × 10 cm (paquete)",
                PrecioVenta = 50m,
                Cantidad = 188
            };

            IsCashOpen = isOpen;
            FilteredProducts = [product];
            CartItems = units == 0 ? [] : [new CartItemViewModel(product, units, product.PrecioVenta.Value)];
        }
    }
}
