using Avalonia.Controls;
using Avalonia.Threading;

namespace LabelStock.Desktop.Views;

public partial class LabelFormFields : UserControl
{
    public LabelFormFields()
    {
        InitializeComponent();

        AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            // New label with nothing filled in: wait for a scan. Otherwise start at the description.
            if (string.IsNullOrEmpty(BarcodeBox.Text) && string.IsNullOrEmpty(IdBox.Text))
            {
                BarcodeBox.Focus();
            }
            else
            {
                DescriptionBox.Focus();
            }
        });
    }
}
