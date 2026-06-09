using Avalonia.Controls;
using Mapress.ViewModels.ToolConfigs;

namespace Mapress.Views.ToolConfigs;

public partial class BucketFillConfig : UserControl
{
    public BucketFillConfig()
    {
        InitializeComponent();

        DataContext = new BucketFillConfigViewModel();
    }
}