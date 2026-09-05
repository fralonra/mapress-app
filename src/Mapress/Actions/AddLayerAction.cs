using System;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class AddLayerAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;

    public bool IsRaster;
    public ulong? LayerId { get; private set; }

    public override void Execute()
    {
        // TODO: Just panic
        if (IsRaster)
        {
            LayerId = DocumentService.Current.TryNewLayerRaster(DocumentId);
        }
        else
        {
            LayerId = DocumentService.Current.TryNewLayerVector(DocumentId);
        }
    }

    public override void Undo()
    {
        if (LayerId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(AddLayerAction)} layer id is null");
        }

        DocumentService.Current.TryRemoveLayer(DocumentId, (ulong)LayerId);
    }
}