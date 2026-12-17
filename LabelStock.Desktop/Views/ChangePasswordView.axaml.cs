using Avalonia.Controls;
using Avalonia.Threading;

namespace LabelStock.Desktop.Views;

public partial class ChangePasswordView : UserControl
{
    public ChangePasswordView()
    {
        InitializeComponent();

        AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => CurrentBox.Focus());
    }
}
