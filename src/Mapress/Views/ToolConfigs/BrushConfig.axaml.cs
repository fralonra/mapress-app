using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class BrushConfig : UserControl
{
    public BrushConfig()
    {
        InitializeComponent();

        DataContext = new BrushConfigViewModel();
    }
}