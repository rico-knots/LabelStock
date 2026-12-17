using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Models;

namespace LabelStock.Desktop.ViewModels;

/// <summary>
/// One row in a list of labels (the scan screen and the admin table).
/// The row owns its own commands, so the XAML can simply bind to them.
/// </summary>
public sealed class LabelRowViewModel
{
    private const string Dash = "–";

    public LabelRowViewModel(
        LabelSummary label,
        Action<LabelRowViewModel>? open = null,
        Action<LabelRowViewModel>? edit = null,
        Action<LabelRowViewModel>? delete = null)
    {
        Label = label;
        OpenCommand = new RelayCommand(() => open?.Invoke(this));
        EditCommand = new RelayCommand(() => edit?.Invoke(this));
        DeleteCommand = new RelayCommand(() => delete?.Invoke(this));
    }

    public LabelSummary Label { get; }

    public int Id => Label.Id;
    public string Customer => Label.Customer;
    public string LabelIdText => string.IsNullOrEmpty(Label.LabelId) ? Dash : Label.LabelId;
    public string BarcodeText => string.IsNullOrEmpty(Label.Barcode) ? Dash : Label.Barcode;
    public string Description => Label.Description;

    /// <summary>The small grey line under the description: "Fresh Market BV · ID 1042".</summary>
    public string Subtitle => string.IsNullOrEmpty(Label.LabelId)
        ? Label.Customer
        : $"{Label.Customer} · ID {Label.LabelId}";

    public string StockText => Label.Stock.ToString(CultureInfo.CurrentCulture);

    public bool InStock => Label.Stock > 0;
    public bool OutOfStock => !InStock;

    public IRelayCommand OpenCommand { get; }
    public IRelayCommand EditCommand { get; }
    public IRelayCommand DeleteCommand { get; }
}
