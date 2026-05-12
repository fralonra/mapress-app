using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class CanvasView : UserControl
{
    public CanvasView()
    {
        InitializeComponent();

        DataContext = new CanvasViewModel();
    }
}