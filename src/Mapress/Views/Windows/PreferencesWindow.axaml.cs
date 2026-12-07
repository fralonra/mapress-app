using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class PreferencesWindow : ReactiveWindow<PreferencesWindowViewModel>
{
    public PreferencesWindow()
    {
        InitializeComponent();

        ViewModel = new PreferencesWindowViewModel();

        this.WhenActivated(d => { });
    }
}