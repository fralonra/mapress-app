using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ToolConfig : ReactiveUserControl<ToolConfigViewModel>
{
    public ToolConfig()
    {
        InitializeComponent();

        ViewModel = new ToolConfigViewModel();

        this.WhenActivated(d => { });
    }
}