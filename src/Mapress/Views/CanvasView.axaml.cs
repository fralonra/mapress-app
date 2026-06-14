using Mapress.ViewModels;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class CanvasView : ReactiveUserControl<CanvasViewModel>
{
    public CanvasView()
    {
        InitializeComponent();

        ViewModel = new CanvasViewModel();
    }
}