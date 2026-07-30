using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class BucketFillConfig : ReactiveUserControl<BucketFillConfigViewModel>
{
    public BucketFillConfig()
    {
        InitializeComponent();

        ViewModel = new BucketFillConfigViewModel();

        this.WhenActivated(d => { });
    }
}