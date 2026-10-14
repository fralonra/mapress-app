using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class RemoveMarkAction(string label) : ActionBase(label)
{
    private readonly List<(Mark, ulong)> _marks = [];

    public required Guid DocumentId;
    public required ulong LayerId;
    public required ulong[] MarkIds;

    public override void Execute()
    {
        _marks.Clear();

        foreach (var markId in MarkIds)
        {
            var mark = MarkService.Current.Get(DocumentId, markId)!.Data;
            var index = DocumentService.Current.TryRemoveMark(DocumentId, LayerId, markId);

            _marks.Add((mark, index));
        }
    }

    public override void Undo()
    {
        if (_marks.Count == 0)
        {
            throw new ApplicationException($"Failed to undo {typeof(RemoveMarkAction)}: mark is null");
        }

        foreach (var (mark, index) in _marks)
        {
            DocumentService.Current.TryAddMark(DocumentId, LayerId, index, mark);
        }
    }
}