using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class InspectConfig : ReactiveUserControl<InspectConfigViewModel>
{
    public InspectConfig()
    {
        InitializeComponent();

        ViewModel = new InspectConfigViewModel();

        this.WhenActivated(d => { });
    }
}