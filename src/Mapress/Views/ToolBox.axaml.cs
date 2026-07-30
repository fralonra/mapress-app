using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ToolBox : ReactiveUserControl<ToolBoxViewModel>
{
    public ToolBox()
    {
        InitializeComponent();

        ViewModel = new ToolBoxViewModel();

        this.WhenActivated(d => { });
    }
}