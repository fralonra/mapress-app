using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class StatusBar : ReactiveUserControl<StatusBarViewModel>
{
    public StatusBar()
    {
        InitializeComponent();

        ViewModel = new StatusBarViewModel();

        this.WhenActivated(d => { });
    }
}