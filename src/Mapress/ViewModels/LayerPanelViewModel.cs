using System;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Mapress.Models;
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
            .WhenAnyValue(x => x.CurrentLayer)
            .Subscribe(value =>
            {
                SubViewModel?.Dispose();
                SubViewModel = null;

                if (WorkspaceService.Current.CurrentDocumentId is Guid documentId)
                {
                    if (value is LayerModel layer)
                    {
                        if (layer?.IsRaster() ?? false)
                        {
                            SubViewModel = new RasterLayerViewModel(documentId, layer.Id);
                        }
                        else if (layer?.IsVector() ?? false)
                        {
                            SubViewModel = new VectorLayerViewModel(documentId, layer.Id);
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
