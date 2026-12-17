using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LabelStock.Desktop.ViewModels;

/// <summary>The checked and cleaned-up values of the label form.</summary>
public sealed record LabelFormData(
    string? LabelId, string? Barcode, string Customer, string Description, int Stock, int BoxUnits);

/// <summary>
/// The fields and the checks shared by "New label" and "Edit label".
/// The form itself (the XAML) is LabelFormFields.axaml and is used by both screens.
/// </summary>
public abstract partial class LabelFormViewModelBase : ViewModelBase
{
    [ObservableProperty]
    private string _labelId = "";

    [ObservableProperty]
    private string _barcode = "";

    [ObservableProperty]
    private string _description = "";

    [ObservableProperty]
    private string _customer = "";

    [ObservableProperty]
    private string _stockText = "0";

    [ObservableProperty]
    private string _boxUnitsText = "";

    [ObservableProperty]
    private string _error = "";

    /// <summary>
    /// Checks the form. On a problem it sets <see cref="Error"/> in plain language and returns null.
    /// </summary>
    protected LabelFormData? ReadForm()
    {
        var labelId = LabelId.Trim();
        var barcode = Barcode.Trim();
        var description = Description.Trim();
        var customer = Customer.Trim();

        if (labelId.Length == 0 && barcode.Length == 0)
        {
            Error = "Fill in an ID or a barcode (at least one of them).";
            return null;
        }

        if (description.Length == 0)
        {
            Error = "Fill in a description.";
            return null;
        }

        if (customer.Length == 0)
        {
            Error = "Fill in the customer.";
            return null;
        }

        var stock = 0;
        if (!string.IsNullOrWhiteSpace(StockText)
            && (!int.TryParse(StockText, NumberStyles.Integer, CultureInfo.CurrentCulture, out stock) || stock < 0))
        {
            Error = "Stock must be a whole number, 0 or more.";
            return null;
        }

        if (!int.TryParse(BoxUnitsText, NumberStyles.Integer, CultureInfo.CurrentCulture, out var boxUnits) || boxUnits < 1)
        {
            Error = "Units per box must be a whole number, 1 or more.";
            return null;
        }

        Error = "";
        return new LabelFormData(
            labelId.Length == 0 ? null : labelId,
            barcode.Length == 0 ? null : barcode,
            customer, description, stock, boxUnits);
    }
}
