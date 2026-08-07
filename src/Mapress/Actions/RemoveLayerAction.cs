using System;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class RemoveLayerAction(string label) : ActionBase(label)
{
    private Layer? _layer;

    public required Guid DocumentId;
    public required ulong Index;
    public required ulong LayerId;

    public override void Execute()
    {
        _layer = LayerService.Current.Get(DocumentId, LayerId)?.Data;
        DocumentService.Current.TryRemoveLayer(DocumentId, LayerId);
    }

    public override void Undo()
    {
        if (_layer is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(RemoveLayerAction)}: layer is null");
        }

        DocumentService.Current.TryAddLayer(DocumentId, Index, _layer);
    }
}