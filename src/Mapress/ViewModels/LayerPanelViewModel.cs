using System;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LayerPanelViewModel : ViewModelBase
{
    [Reactive] private LayerViewModel? _subViewModel;

    public LayerPanelViewModel()
    {
        var vmPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentLayerId)
            .Subscribe(value =>
            {
                SubViewModel?.Dispose();

                if (value is Guid id)
                {
                    if (LayerService.Current.IsRaster(id))
                    {
                        SubViewModel = new RasterLayerViewModel(id);
                    }
                    else if (LayerService.Current.IsVector(id))
                    {
                        SubViewModel = new VectorLayerViewModel(id);
                    }
                    else
                    {
                        SubViewModel = null;
                    }
                }
                else
                {
                    SubViewModel = null;
                }
            });
        this.WhenActivated(d =>
        {
            Disposable
                .Create(() => SubViewModel?.Dispose())
                .DisposeWith(d);

            vmPipeline.DisposeWith(d);
        });
    }
}
