using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabelStock.Core.Abstractions;
using LabelStock.Core.Models;
using LabelStock.Desktop.Services;

namespace LabelStock.Desktop.ViewModels;

/// <summary>Screen 2: one label, with big buttons to change how many are in stock.</summary>
public partial class LabelDetailViewModel : ViewModelBase
{
    private readonly IStockService _stock;
    private readonly Navigator _navigator;
    private int _labelId;

    public LabelDetailViewModel(IStockService stock, Navigator navigator)
    {
        _stock = stock;
        _navigator = navigator;
    }

    [ObservableProperty]
    private string _description = "";

    [ObservableProperty]
    private string _customer = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasLabelId))]
    private string _labelIdText = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBarcode))]
    private string _barcode = "";

    /// <summary>How many units are in one full box.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasBox))]
    [NotifyPropertyChangedFor(nameof(BoxText))]
    [NotifyPropertyChangedFor(nameof(BoxMinusText))]
    [NotifyPropertyChangedFor(nameof(BoxPlusText))]
    private int _boxUnits;

    /// <summary>The number that is stored right now.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChange))]
    [NotifyPropertyChangedFor(nameof(ChangeText))]
    [NotifyPropertyChangedFor(nameof(SavedText))]
    private int _savedQuantity;

    /// <summary>The number on screen, which may not be saved yet.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasChange))]
    [NotifyPropertyChangedFor(nameof(ChangeText))]
    private int _quantity;

    /// <summary>The same number as text, for the box the user can type in.</summary>
    [ObservableProperty]
    private string _quantityText = "0";

    [ObservableProperty]
    private bool _justSaved;

    [ObservableProperty]
    private string _error = "";

    public bool HasLabelId => !string.IsNullOrEmpty(LabelIdText);
    public bool HasBarcode => !string.IsNullOrEmpty(Barcode);
    public bool HasBox => BoxUnits > 0;
    public string BoxText => $"1 box = {BoxUnits} units";
    public string BoxMinusText => $"−{BoxUnits}";
    public string BoxPlusText => $"+{BoxUnits}";
    public bool HasChange => Quantity != SavedQuantity;

    public string ChangeText
    {
        get
        {
            var difference = Quantity - SavedQuantity;
            var sign = difference > 0 ? "+" : "";
            return $"It was {SavedQuantity}, now {Quantity} ({sign}{difference}). Press Save to keep this.";
        }
    }

    public string SavedText => $"Saved. {Description}: {SavedQuantity} in stock.";

    /// <summary>Called by whoever opens this screen.</summary>
    public void Start(LabelSummary label)
    {
        _labelId = label.Id;
        Description = label.Description;
        Customer = label.Customer;
        LabelIdText = label.LabelId ?? "";
        Barcode = label.Barcode ?? "";
        BoxUnits = label.BoxUnits;
        SavedQuantity = label.Stock;
        Quantity = label.Stock;
        JustSaved = false;
    }

    partial void OnQuantityChanged(int value)
    {
        JustSaved = false;
        Error = "";

        var text = value.ToString(CultureInfo.CurrentCulture);
        if (QuantityText != text)
        {
            QuantityText = text;
        }
    }

    partial void OnQuantityTextChanged(string value)
    {
        // Typed numbers are accepted when they are whole numbers of 0 or more.
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.CurrentCulture, out var number) && number >= 0)
        {
            Quantity = number;
        }
    }

    [RelayCommand]
    private void Decrease() => Quantity = Math.Max(0, Quantity - 1);

    [RelayCommand]
    private void Increase() => Quantity++;

    /// <summary>Takes one whole box out (for example -10). Never goes below zero.</summary>
    [RelayCommand]
    private void DecreaseBox() => Quantity = Math.Max(0, Quantity - BoxUnits);

    /// <summary>Adds one whole box (for example +10).</summary>
    [RelayCommand]
    private void IncreaseBox() => Quantity += BoxUnits;

    [RelayCommand]
    private async Task SaveAsync()
    {
        try
        {
            await _stock.SetQuantityAsync(_labelId, Quantity);
            SavedQuantity = Quantity;
            JustSaved = true;
        }
        catch (Exception)
        {
            Error = "Could not save. Please try again.";
        }
    }

    [RelayCommand]
    private void Back() => _navigator.GoTo<ScanViewModel>();
}
