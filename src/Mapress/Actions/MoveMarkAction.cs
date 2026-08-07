using System;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveMarkAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong LayerId;
    public required int From;
    public required int To;

    public override void Execute()
    {
        LayerService.Current.TryMoveMark(DocumentId, LayerId, From, To);
    }

    public override void Undo()
    {
        LayerService.Current.TryMoveMark(DocumentId, LayerId, To, From);
    }
}