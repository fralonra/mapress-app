using System;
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
                        SubViewModel = LayerService.Current.GetOrRegisterViewModel(documentId, layer.Id);
                    }
                }
            });
        Disposables.Add(vmPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        SubViewModel?.Dispose();
    }
}
