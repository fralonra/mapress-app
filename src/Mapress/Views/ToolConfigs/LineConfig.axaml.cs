using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LineConfig : ReactiveUserControl<LineConfigViewModel>
{
    public LineConfig()
    {
        InitializeComponent();

        ViewModel = new LineConfigViewModel();

        this.WhenActivated(d => { });
    }
}