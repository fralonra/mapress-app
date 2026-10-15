using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class RemoveMarkAction(string label) : ActionBase(label)
{
    private readonly List<(Mark, ulong, ulong)> _marks = [];

    public required Guid DocumentId;
    public required ulong[] MarkIds;

    public override void Execute()
    {
        _marks.Clear();

        foreach (var markId in MarkIds)
        {
            var mark = MarkService.Current.Get(DocumentId, markId)!.Data;
            var layerId = (ulong)DocumentService.Current.GetLayerIndexOfMark(DocumentId, markId)!;
            var index = DocumentService.Current.TryRemoveMark(DocumentId, layerId, markId);

            _marks.Add((mark, layerId, index));
        }
    }

    public override void Undo()
    {
        if (_marks.Count == 0)
        {
            throw new ApplicationException($"Failed to undo {typeof(RemoveMarkAction)}: mark is null");
        }

        foreach (var (mark, layerId, index) in _marks)
        {
            DocumentService.Current.TryAddMark(DocumentId, layerId, index, mark);
        }
    }
}