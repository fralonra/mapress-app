using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LabelPanel : ReactiveUserControl<LabelPanelViewModel>
{
    public LabelPanel()
    {
        InitializeComponent();

        ViewModel = new LabelPanelViewModel();

        this.WhenActivated(d => { });
    }
}