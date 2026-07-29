using System;
using Avalonia;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class PointAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong LayerId;
    public required Guid LayerUId;
    public required Point Position;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    private ulong? _markId;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _markId = document.TryNewPoint(LayerId, Position) ??
            throw new ApplicationException("Failed to add new point mark");

        var mark = document.TryGetMark((ulong)_markId) ??
            throw new ApplicationException($"Cannot find point mark {_markId}");

        if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
        {
            mark.SetSymbolRef(symbolSet.ToString(), symbol);
        }
        mark.NewLabel();
        mark.GetLabel()?.SetText($"Mark {_markId}");

        DocumentService.Current.RegisterMark(DocumentId, LayerUId, mark);
        DocumentService.Current.DeselecAllMarks(DocumentId);
        DocumentService.Current.SelectMark(DocumentId, (ulong)_markId);
    }

    public override void Undo()
    {
        if (_markId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(PointAction)} mark id is null");
        }

        DocumentService.Current.TryRemoveMark(DocumentId, LayerUId, (ulong)_markId);
        DocumentService.Current.DeselectMark(DocumentId, (ulong)_markId);
    }
}