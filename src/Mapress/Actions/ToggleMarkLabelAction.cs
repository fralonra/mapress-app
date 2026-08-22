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
            var mark = MarkService.Current.Get(DocumentId, markId)!;
            var label = mark.GetLabel();
            if (label is null)
            {
                mark?.NewLabel();
                mark?.GetLabel()?.SetText($"Mark {markId}");

                LabelService.Current.GetOrRegister(DocumentId, markId);
            }
            else
            {
                _labels.TryAdd(markId, label);
                mark.RemoveLabel();

                LabelService.Current.Remove(DocumentId, markId);
            }
        }
    }

    public override void Undo()
    {
        foreach (var markId in MarkIds)
        {
            var label = _labels.GetValueOrDefault(markId);
            var mark = MarkService.Current.Get(DocumentId, markId)!;
            if (label is null)
            {
                mark.RemoveLabel();
                LabelService.Current.Remove(DocumentId, markId);
            }
            else
            {
                mark.SetLabel(label);
                LabelService.Current.GetOrRegister(DocumentId, markId);
            }
        }
    }
}