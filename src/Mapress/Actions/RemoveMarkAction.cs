using System;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class RemoveMarkAction(string label) : ActionBase(label)
{
    private Mark? _mark;

    public required Guid DocumentId;
    public required Guid LayerId;
    public required ulong MarkId;

    public override void Execute()
    {
        _mark = DocumentService.Current.GetMark(DocumentId, MarkId)?.Data;
        DocumentService.Current.TryRemoveMark(DocumentId, LayerId, MarkId);
    }

    public override void Undo()
    {
        if (_mark is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(RemoveMarkAction)}: mark is null");
        }

        DocumentService.Current.TryAddMark(DocumentId, LayerId, _mark);
    }
}