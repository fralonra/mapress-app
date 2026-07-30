using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LayerPanel : ReactiveUserControl<LayerPanelViewModel>
{
    public LayerPanel()
    {
        InitializeComponent();

        ViewModel = new LayerPanelViewModel();

        this.WhenActivated(d => { });
    }
}