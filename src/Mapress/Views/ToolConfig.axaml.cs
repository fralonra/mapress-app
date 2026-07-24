using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ToolConfig : UserControl
{
    public ToolConfig()
    {
        InitializeComponent();

        DataContext = new ToolConfigViewModel();
    }
}