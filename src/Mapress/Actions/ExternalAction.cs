using System;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ExternalAction(string label) : ActionBase(label)
{
    private ulong? _markId;

    public required Guid DocumentId;
    public required External External;
    public required ulong LayerId;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _markId = document.TryNewExternal(LayerId, External) ??
            throw new ApplicationException("Failed to add new external mark");

        var mark = document.TryGetMark((ulong)_markId);
        mark.NewLabel();
        mark.GetLabel()?.SetText($"Mark {_markId}");

        LayerService.Current.RegisterMark(DocumentId, LayerId, mark);
        DocumentService.Current.DeselectAllMarks(DocumentId);
        DocumentService.Current.SelectMark(DocumentId, (ulong)_markId);
    }

    public override void Undo()
    {
        if (_markId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(ExternalAction)} mark id is null");
        }

        DocumentService.Current.TryRemoveMark(DocumentId, LayerId, (ulong)_markId);
        DocumentService.Current.DeselectMark(DocumentId, (ulong)_markId);
    }
}