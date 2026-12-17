using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Abstractions;
using LabelStock.Desktop.Services;

namespace LabelStock.Desktop.ViewModels;

/// <summary>Screen 3: add a label the system doesn't know yet.</summary>
public partial class NewLabelViewModel : LabelFormViewModelBase
{
    private readonly ILabelService _labels;
    private readonly Navigator _navigator;

    public NewLabelViewModel(ILabelService labels, Navigator navigator)
    {
        _labels = labels;
        _navigator = navigator;
    }

    /// <summary>True when the code was scanned on the previous screen and was not found.</summary>
    [ObservableProperty]
    private bool _isFromScan;

    /// <summary>Called by whoever opens this screen. Pass the scanned barcode, or null to start empty.</summary>
    public void Start(string? scannedBarcode)
    {
        Barcode = scannedBarcode ?? "";
        IsFromScan = !string.IsNullOrEmpty(scannedBarcode);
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
            var created = await _labels.CreateAsync(
                form.LabelId, form.Barcode, form.Customer, form.Description, form.Stock, form.BoxUnits);

            _navigator.GoTo<LabelDetailViewModel>().Start(created);
        }
        catch (InvalidOperationException ex)
        {
            // For example: this barcode already exists.
            Error = ex.Message;
        }
        catch (Exception)
        {
            Error = "Could not save the label. Please try again.";
        }
    }

    [RelayCommand]
    private void Cancel() => _navigator.GoTo<ScanViewModel>();
}
