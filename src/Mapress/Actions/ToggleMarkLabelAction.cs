using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ToggleMarkLabelAction(string label) : ActionBase(label)
{
    private readonly Dictionary<ulong, Label> _labels = [];

    public required Guid DocumentId;
    public required ulong[] MarkIds;

    public override void Execute()
    {
        foreach (var markId in MarkIds)
        {
            var mark = MarkService.Current.Get(DocumentId, markId)?.Data!;
            var label = mark.GetLabel();
            if (label is null)
            {
                mark?.NewLabel();
                mark?.GetLabel()?.SetText($"Mark {markId}");
            }
            else
            {
                _labels.TryAdd(markId, label);
                mark.RemoveLabel();
            }
        }
    }

    public override void Undo()
    {
        foreach (var markId in MarkIds)
        {
            var label = _labels.GetValueOrDefault(markId);
            var mark = MarkService.Current.Get(DocumentId, markId)?.Data!;
            if (label is null)
            {
                mark.RemoveLabel();
            }
            else
            {
                mark.AddLabel(label);
            }
        }
    }
}