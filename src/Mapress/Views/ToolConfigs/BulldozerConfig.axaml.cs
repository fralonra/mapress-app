using Avalonia.Controls;
using Mapress.ViewModels.ToolConfigs;

namespace Mapress.Views.ToolConfigs;

public partial class BulldozerConfig : UserControl
{
    public BulldozerConfig()
    {
        InitializeComponent();

        DataContext = new BulldozerConfigViewModel();
    }
}