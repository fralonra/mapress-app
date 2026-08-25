using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class MenuBar : ReactiveUserControl<MenuBarViewModel>
{
    public MenuBar()
    {
        InitializeComponent();

        ViewModel = new MenuBarViewModel();

        this.WhenActivated(d => { });
    }
}