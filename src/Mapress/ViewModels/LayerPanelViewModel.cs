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
                SubViewModel = null;

                if (WorkspaceService.Current.CurrentDocumentId is Guid documentId)
                {
                    if (value is ulong id)
                    {
                        var layer = LayerService.Current.Get(documentId, id);
                        if (layer?.IsRaster() ?? false)
                        {
                            SubViewModel = new RasterLayerViewModel(documentId, id);
                        }
                        else if (layer?.IsVector() ?? false)
                        {
                            SubViewModel = new VectorLayerViewModel(documentId, id);
                        }
                    }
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
