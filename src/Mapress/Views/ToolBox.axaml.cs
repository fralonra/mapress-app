using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class ToolBox : UserControl
{
    public ToolBox()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<ToolBoxViewModel>() ?? new ToolBoxViewModel();
    }
}