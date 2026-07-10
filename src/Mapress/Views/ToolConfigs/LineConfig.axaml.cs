using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class LineConfig : UserControl
{
    public LineConfig()
    {
        InitializeComponent();

        DataContext = new LineConfigViewModel();
    }
}