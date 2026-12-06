using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SistemaRocaMaya.Services;

namespace SistemaRocaMaya.Views;

public sealed class TaxIdTextBox : TextBox
{
    public TaxIdTextBox()
    {
        MaxLength = CustomerFields.IdentificationLimit(isCompany: true);
        AllowDrop = false;
        DataObject.AddPastingHandler(this, OnPasting);
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        base.OnPreviewTextInput(e);
        if (!CanInsert(e.Text)) e.Handled = true;
    }

    private void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text || !CanInsert(text))
            e.CancelCommand();
    }

    private bool CanInsert(string text) => CustomerFields.DigitsOnly(text) &&
        Text.Length - SelectionLength + text.Length <= MaxLength;
}
