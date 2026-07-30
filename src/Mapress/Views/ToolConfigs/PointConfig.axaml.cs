using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class PointConfig : ReactiveUserControl<PointConfigViewModel>
{
    public PointConfig()
    {
        InitializeComponent();

        ViewModel = new PointConfigViewModel();

        this.WhenActivated(d => { });
    }
}