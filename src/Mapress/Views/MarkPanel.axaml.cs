using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class MarkPanel : ReactiveUserControl<MarkPanelViewModel>
{
    public MarkPanel()
    {
        InitializeComponent();

        ViewModel = new MarkPanelViewModel();

        this.WhenActivated(d => { });
    }
}