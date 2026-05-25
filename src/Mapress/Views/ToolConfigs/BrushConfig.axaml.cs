using Avalonia.Controls;
using Mapress.ViewModels.ToolConfigs;

namespace Mapress.Views.ToolConfigs;

public partial class BrushConfig : UserControl
{
    public BrushConfig()
    {
        InitializeComponent();

        DataContext = new BrushConfigViewModel();
    }
}