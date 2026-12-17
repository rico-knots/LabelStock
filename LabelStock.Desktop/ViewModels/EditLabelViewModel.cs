using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Models;
using LabelStock.Desktop.Services;

namespace LabelStock.Desktop.ViewModels;

/// <summary>Screen 5b: change the details of an existing label (opened from the admin list).</summary>
public partial class EditLabelViewModel : LabelFormViewModelBase
{
    private readonly ILabelService _labels;
    private readonly Navigator _navigator;
    private int _entryId;

    public EditLabelViewModel(ILabelService labels, Navigator navigator)
    {
        _labels = labels;
        _navigator = navigator;
    }

    /// <summary>Called by whoever opens this screen.</summary>
    public void Start(LabelSummary label)
    {
        _entryId = label.Id;
        LabelId = label.LabelId ?? "";
        Barcode = label.Barcode ?? "";
        Description = label.Description;
        Customer = label.Customer;
        StockText = label.Stock.ToString(CultureInfo.CurrentCulture);
        BoxUnitsText = label.BoxUnits.ToString(CultureInfo.CurrentCulture);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (ReadForm() is not { } form)
        {
            return;
        }

        try
        {
            await _labels.UpdateAsync(
                _entryId, form.LabelId, form.Barcode, form.Customer, form.Description, form.Stock, form.BoxUnits);

            _navigator.GoTo<AdminViewModel>();
        }
        catch (InvalidOperationException ex)
        {
            Error = ex.Message;
        }
        catch (Exception)
        {
            Error = "Could not save the changes. Please try again.";
        }
    }

    [RelayCommand]
    private void Cancel() => _navigator.GoTo<AdminViewModel>();
}
