using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class CanvasView : UserControl
{
    public CanvasView()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<CanvasViewModel>() ?? new CanvasViewModel();
    }
}