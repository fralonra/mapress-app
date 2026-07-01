using System;
using Avalonia;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class PointAction(string label) : ActionBase(label)
{
    public required DocumentModel Document;
    public required ulong LayerId;
    public required Guid LayerUId;
    public required Point Position;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    private ulong? _mark_id;

    public override void Execute()
    {
        _mark_id = Document.TryNewPoint(LayerId, Position) ?? throw new ApplicationException("Failed to add new point mark");

        var mark = Document.TryGetMark((ulong)_mark_id) ?? throw new ApplicationException($"Cannot find point mark {_mark_id}");

        if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
        {
            mark.SetSymbolRef(symbolSet.ToString(), symbol);
        }

        LayerService.Current.RegisterMark(LayerUId, mark);
    }

    public override void Undo()
    {
        if (_mark_id is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(PointAction)} mark id is null");
        }

        Document.TryRemoveMark((ulong)_mark_id);

        LayerService.Current.RemoveMark(LayerUId, (ulong)_mark_id);
    }
}