using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LabelConfig : ReactiveUserControl<LabelConfigViewModel>
{
    public LabelConfig()
    {
        InitializeComponent();

        ViewModel = new LabelConfigViewModel();

        this.WhenActivated(d => { });
    }
}