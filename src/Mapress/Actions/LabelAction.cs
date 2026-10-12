using System;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class LabelAction(string label) : ActionBase(label)
{
    private ulong? _markId;

    public required Guid DocumentId;
    public required ulong LayerId;
    public required string Text;
    public required Color Fill;
    public required LabelPosition Position;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _markId = document.TryNewLabel(LayerId, Text, Fill, Position) ??
            throw new ApplicationException("Failed to add new label mark");

        var mark = document.TryGetMark((ulong)_markId);
        mark.GetLabel()!.SetPosition(Position);

        LayerService.Current.RegisterMark(DocumentId, LayerId, mark);
        LabelService.Current.GetOrRegister(DocumentId, (ulong)_markId);
        DocumentService.Current.DeselectAllMarks(DocumentId);
        DocumentService.Current.SelectMark(DocumentId, (ulong)_markId);
    }

    public override void Undo()
    {
        if (_markId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(LabelAction)} mark id is null");
        }

        DocumentService.Current.TryRemoveMark(DocumentId, LayerId, (ulong)_markId);
        DocumentService.Current.DeselectMark(DocumentId, (ulong)_markId);
        LabelService.Current.Remove(DocumentId, (ulong)_markId);
    }
}