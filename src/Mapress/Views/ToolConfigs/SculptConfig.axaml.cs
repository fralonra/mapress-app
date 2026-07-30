using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class SculptConfig : ReactiveUserControl<SculptConfigViewModel>
{
    public SculptConfig()
    {
        InitializeComponent();

        ViewModel = new SculptConfigViewModel();

        this.WhenActivated(d => { });
    }
}