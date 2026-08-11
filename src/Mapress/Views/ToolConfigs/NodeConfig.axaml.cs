using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class NodeConfig : ReactiveUserControl<NodeConfigViewModel>
{
    public NodeConfig()
    {
        InitializeComponent();

        ViewModel = new NodeConfigViewModel();

        this.WhenActivated(d => { });
    }
}