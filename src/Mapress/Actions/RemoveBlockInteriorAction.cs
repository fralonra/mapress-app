using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class RemoveBlockInteriorAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong Index;
    public required ulong MarkId;

    private Point[]? _originalPath;

    public override void Execute()
    {
        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            _originalPath ??= model.TryGetInterior(Index);

            model.TryRemoveInterior(Index);
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a block");
        }

        MarkService.Current.DeselectAllNodes(DocumentId, MarkId);
    }

    public override void Undo()
    {
        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            model.Data.InsertBlockInterior(Index, [.. _originalPath!]);
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a block");
        }

        MarkService.Current.DeselectAllNodes(DocumentId, MarkId);
    }
}