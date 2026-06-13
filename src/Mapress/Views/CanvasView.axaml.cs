using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class CanvasView : ReactiveUserControl<CanvasViewModel>
{
    public CanvasView()
    {
        InitializeComponent();

        ViewModel = new CanvasViewModel();

        //     this.WhenActivated(d =>
        //     {
        //     DataNotifierService.Current
        //         .WhenAnyValue(x => x.CurrentDocument)
        //         .Subscribe(_ => ViewModel = new CanvasViewModel();)
        //             .DisposeWith(d);
        // });
    }
}