using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation.Peers;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.Views;

public enum FieldRule
{
    None, Name, Required, Phone, Identity, RequiredIdentity, Rtn, RequiredRtn, Email,
    Quantity, Cost, OptionalCost, SalePrice, OptionalSalePrice, TaxRate
}

public sealed class FieldFeedback : ContentControl
{
    public static readonly DependencyProperty ErrorMessageProperty = DependencyProperty.Register(
        nameof(ErrorMessage), typeof(string), typeof(FieldFeedback), new PropertyMetadata("", NotifyError));
    public static readonly DependencyProperty PlaceholderProperty = DependencyProperty.Register(
        nameof(Placeholder), typeof(string), typeof(FieldFeedback), new PropertyMetadata(""));

    private FieldRule _rule;
    internal Func<decimal, string?>? AmountConstraint { get; set; }

    public FieldRule Rule
    {
        get => _rule;
        set
        {
            _rule = value;
            if (Content is TextBox box) ConfigureInput(box);
        }
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    private static void NotifyError(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        if (sender is not FieldFeedback feedback || args.NewValue is not string message ||
            string.IsNullOrWhiteSpace(message) || !AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged)) return;

        feedback.Dispatcher.InvokeAsync(() =>
        {
            if (feedback.ErrorMessage == message && feedback.GetTemplateChild("ErrorText") is TextBlock { IsVisible: true } text)
                UIElementAutomationPeer.CreatePeerForElement(text)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }, DispatcherPriority.Loaded);
    }

    public string? ErrorMessage
    {
        get => (string?)GetValue(ErrorMessageProperty);
        set => SetValue(ErrorMessageProperty, value);
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        if (oldContent is TextBox oldBox)
        {
            oldBox.PreviewTextInput -= ValidateTyping;
            oldBox.PreviewKeyDown -= ValidateKey;
            oldBox.TextChanged -= ClearError;
            oldBox.LostKeyboardFocus -= ValidateOnBlur;
            DataObject.RemovePastingHandler(oldBox, ValidatePaste);
        }
        if (oldContent is DatePicker oldDate) oldDate.SelectedDateChanged -= ValidateDate;
        base.OnContentChanged(oldContent, newContent);
        if (newContent is DatePicker date) date.SelectedDateChanged += ValidateDate;
        if (newContent is not TextBox box) return;
        ConfigureInput(box);
        box.PreviewTextInput += ValidateTyping;
        box.PreviewKeyDown += ValidateKey;
        box.TextChanged += ClearError;
        box.LostKeyboardFocus += ValidateOnBlur;
        DataObject.AddPastingHandler(box, ValidatePaste);
    }

    private bool DigitsOnly => Rule is FieldRule.Phone or FieldRule.Identity or FieldRule.RequiredIdentity or
        FieldRule.Rtn or FieldRule.RequiredRtn or FieldRule.Quantity;
    private bool IsAmount => Rule is FieldRule.Cost or FieldRule.OptionalCost or FieldRule.SalePrice or FieldRule.OptionalSalePrice;

    private void ConfigureInput(TextBox box)
    {
        var limit = Rule switch
        {
            FieldRule.Name => CustomerFields.NameLimit,
            FieldRule.Identity or FieldRule.RequiredIdentity => CustomerFields.IdentificationLimit(false),
            FieldRule.Rtn or FieldRule.RequiredRtn => CustomerFields.IdentificationLimit(true),
            _ => 0
        };
        if (limit > 0) box.MaxLength = limit;
        if (DigitsOnly || IsAmount) box.AllowDrop = false;
    }

    private void ClearError(object sender, TextChangedEventArgs e)
    {
        if (Rule != FieldRule.None)
            ErrorMessage = AmountConstraint is { } constraint && ReadAmount() is decimal amount ? constraint(amount) : null;
    }

    private void ValidateOnBlur(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (!Validate() || !IsAmount || !IsVisible || ReadAmount() is not decimal amount || sender is not TextBox box) return;
        var formatted = amount.ToString("F2", CultureInfo.InvariantCulture);
        if (box.Text != formatted) box.SetCurrentValue(TextBox.TextProperty, formatted);
    }

    private void ValidateDate(object? sender, SelectionChangedEventArgs e) => Validate();

    private void ValidateTyping(object sender, TextCompositionEventArgs e)
    {
        if (!CheckInput((TextBox)sender, e.Text)) e.Handled = true;
    }

    private void ValidateKey(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space && !CheckInput((TextBox)sender, " ")) e.Handled = true;
    }

    private void ValidatePaste(object sender, DataObjectPastingEventArgs e)
    {
        if ((DigitsOnly || IsAmount) && (e.DataObject.GetData(DataFormats.UnicodeText) is not string text ||
                                        !CheckInput((TextBox)sender, text))) e.CancelCommand();
    }

    private bool CheckInput(TextBox box, string text)
    {
        if (DigitsOnly) return CheckNumericInput(box, text);
        if (!IsAmount) return true;
        var proposed = box.Text.Remove(box.SelectionStart, box.SelectionLength).Insert(box.SelectionStart, text);
        if (ProductoService.IsAmountInput(proposed)) return true;
        ErrorMessage = "Ingrese solo números y un punto, con hasta dos decimales.";
        return false;
    }

    private bool CheckNumericInput(TextBox box, string text)
    {
        if (!CustomerFields.DigitsOnly(text)) ErrorMessage = "Debe ingresar números.";
        else if (box.MaxLength > 0 && box.Text.Length - box.SelectionLength + text.Length > box.MaxLength)
            ErrorMessage = $"Ingrese {box.MaxLength} dígitos.";
        else return true;
        return false;
    }

    public bool Validate(bool checkAmountConstraint = true)
    {
        if (!IsVisible || !IsEnabled || Rule == FieldRule.None) return true;
        if (Content is DatePicker date && Rule == FieldRule.Required)
        {
            ErrorMessage = date.SelectedDate.HasValue ? null : "Ingrese una fecha.";
            return ErrorMessage is null;
        }
        if (Content is not TextBox box) return true;
        var text = box.Text;
        ErrorMessage = Rule switch
        {
            FieldRule.Name => CustomerFields.NameError(text),
            FieldRule.Required => string.IsNullOrWhiteSpace(text) ? "Este campo es obligatorio." : null,
            FieldRule.Phone => CustomerFields.PhoneError(text),
            FieldRule.Identity or FieldRule.RequiredIdentity => CustomerFields.IdentificationError(text, false, Rule == FieldRule.RequiredIdentity),
            FieldRule.Rtn or FieldRule.RequiredRtn => CustomerFields.IdentificationError(text, true, Rule == FieldRule.RequiredRtn),
            FieldRule.Email => ProveedorService.EmailError(text),
            FieldRule.Quantity => CustomerFields.DigitsOnly(text) && int.TryParse(text, out var quantity) && quantity > 0
                ? null : "Ingrese una cantidad mayor que cero.",
            _ => ValidateAmount(box, checkAmountConstraint)
        };
        return ErrorMessage is null;
    }

    private string? ValidateAmount(TextBox box, bool checkAmountConstraint)
    {
        if (box.Text.Length == 0)
            return Rule is FieldRule.OptionalCost or FieldRule.OptionalSalePrice ? null : "Este campo es obligatorio.";
        if (Rule == FieldRule.TaxRate)
            return !Validation.GetHasError(box) && decimal.TryParse(box.Text, out var rate) && rate is >= 0 and <= 100
                ? null : "Ingrese un porcentaje entre 0 y 100.";
        if (!ProductoService.TryParseAmount(box.Text, out var amount)) return "Ingrese un número con hasta dos decimales.";
        if ((Rule is FieldRule.SalePrice or FieldRule.OptionalSalePrice) && amount <= 0) return "Ingrese un precio mayor que cero.";
        return checkAmountConstraint ? AmountConstraint?.Invoke(amount) : null;
    }

    internal decimal? ReadAmount() => Content is TextBox box && ProductoService.TryParseAmount(box.Text, out var amount)
        ? amount : null;

    internal static bool ValidatePrices(FieldFeedback cost, FieldFeedback price, decimal? fallbackPrice = null, decimal minimumCost = 0m)
    {
        if (!cost.IsVisible) return true;
        if (!(cost.Validate() & price.Validate())) return false;
        var salePrice = price.ReadAmount() ?? fallbackPrice;
        if (salePrice is null || salePrice >= Math.Max(cost.ReadAmount() ?? 0m, minimumCost)) return true;
        price.ErrorMessage = ProductoService.SalePriceBelowCost;
        return false;
    }

    public static bool ValidateAll(DependencyObject root)
    {
        if (root is UIElement { IsVisible: false }) return true;
        if (root is FieldFeedback field) return field.Validate();
        var valid = true;
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
            valid &= ValidateAll(VisualTreeHelper.GetChild(root, index));
        return valid;
    }
}
