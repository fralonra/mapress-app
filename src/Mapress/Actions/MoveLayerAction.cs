using System;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveLayerAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required int From;
    public required int To;

    public override void Execute()
    {
        DocumentService.Current.TryMoveLayer(DocumentId, From, To);
    }

    public override void Undo()
    {
        DocumentService.Current.TryMoveLayer(DocumentId, To, From);
    }
}