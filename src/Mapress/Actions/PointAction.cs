using System;
using Avalonia;
using Mapress.Services;
using Mapress.Tools;

namespace Mapress.Actions;

public sealed class PointAction(string label) : ActionBase(label)
{
    private ulong? _markId;

    public required Guid DocumentId;
    public required ulong LayerId;
    public required Point Position;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _markId = document.TryNewPoint(LayerId, Position);

        var mark = document.TryGetMark((ulong)_markId);
        if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
        {
            mark.SetSymbolRef(symbolSet.ToString(), symbol);
        }

        if (PointTool.AddLabelToNewMark)
        {
            mark.NewLabel();
            mark.GetLabel()?.SetText($"Mark {(ulong)_markId}");
        }

        LayerService.Current.RegisterMark(DocumentId, LayerId, mark);
        DocumentService.Current.DeselectAllMarks(DocumentId);
        DocumentService.Current.SelectMark(DocumentId, (ulong)_markId);
    }

    public override void Undo()
    {
        if (_markId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(PointAction)} mark id is null");
        }

        DocumentService.Current.TryRemoveMark(DocumentId, LayerId, (ulong)_markId);
    }
}