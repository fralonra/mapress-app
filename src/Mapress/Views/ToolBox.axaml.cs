using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ToolBox : UserControl
{
    public ToolBox()
    {
        InitializeComponent();

        DataContext = new ToolBoxViewModel();
    }
}