using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class BrushConfig : ReactiveUserControl<BrushConfigViewModel>
{
    public BrushConfig()
    {
        InitializeComponent();

        ViewModel = new BrushConfigViewModel();

        this.WhenActivated(d => { });
    }
}