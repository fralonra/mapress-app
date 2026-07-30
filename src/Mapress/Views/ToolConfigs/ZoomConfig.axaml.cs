using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ZoomConfig : ReactiveUserControl<ZoomConfigViewModel>
{
    public ZoomConfig()
    {
        InitializeComponent();

        ViewModel = new ZoomConfigViewModel();

        this.WhenActivated(d => { });
    }
}