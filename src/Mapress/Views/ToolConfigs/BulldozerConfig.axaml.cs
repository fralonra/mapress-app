using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class BulldozerConfig : ReactiveUserControl<BulldozerConfigViewModel>
{
    public BulldozerConfig()
    {
        InitializeComponent();

        ViewModel = new BulldozerConfigViewModel();

        this.WhenActivated(d => { });
    }
}