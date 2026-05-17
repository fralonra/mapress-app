using Avalonia.Controls;
using Mapress.ViewModels.ToolConfigs;

namespace Mapress.Views.ToolConfigs;

public partial class ZoomConfig : UserControl
{
    public ZoomConfig()
    {
        InitializeComponent();

        DataContext = new ZoomConfigViewModel();
    }
}