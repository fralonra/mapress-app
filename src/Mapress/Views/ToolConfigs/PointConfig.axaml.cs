using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class PointConfig : UserControl
{
    public PointConfig()
    {
        InitializeComponent();

        DataContext = new PointConfigViewModel();
    }
}