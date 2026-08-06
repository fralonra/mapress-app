using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ActionBar : ReactiveUserControl<ActionBarViewModel>
{
    public ActionBar()
    {
        InitializeComponent();

        ViewModel = new ActionBarViewModel();

        this.WhenActivated(d => { });
    }
}