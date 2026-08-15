using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class BlockConfig : ReactiveUserControl<BlockConfigViewModel>
{
    public BlockConfig()
    {
        InitializeComponent();

        ViewModel = new BlockConfigViewModel();

        this.WhenActivated(d => { });
    }
}