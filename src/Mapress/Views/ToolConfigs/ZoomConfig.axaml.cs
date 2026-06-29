using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ZoomConfig : UserControl
{
    public ZoomConfig()
    {
        InitializeComponent();

        DataContext = new ZoomConfigViewModel();
    }
}