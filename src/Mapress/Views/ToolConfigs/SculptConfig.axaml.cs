using Avalonia.Controls;
using Mapress.ViewModels.ToolConfigs;

namespace Mapress.Views.ToolConfigs;

public partial class SculptConfig : UserControl
{
    public SculptConfig()
    {
        InitializeComponent();

        DataContext = new SculptConfigViewModel();
    }
}