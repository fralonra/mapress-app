using System;
using System.Collections.Generic;
using System.Linq;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class LineAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong LayerId;
    public required Guid LayerUId;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    private Mark? _mark;
    private ulong? _markId;
    private List<Point> _path = [];

    public override void Execute()
    {
        if (_markId is null)
        {
            var document = DocumentService.Current.Get(DocumentId)!;

            _markId = document.TryNewLine(LayerId, []) ??
                throw new ApplicationException("Failed to add new line mark");
            _mark = document.TryGetMark((ulong)_markId) ??
                throw new ApplicationException($"Cannot find line mark {_markId}");

            if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
            {
                _mark?.SetSymbolRef(symbolSet.ToString(), symbol);
            }
            _mark?.NewLabel();
            _mark?.GetLabel()?.SetText($"Mark {_markId}");

            DocumentService.Current.RegisterMark(DocumentId, LayerUId, _mark!);
            DocumentService.Current.DeselecAllMarks(DocumentId);
            DocumentService.Current.SelectMark(DocumentId, (ulong)_markId);
        }

        _mark?.SetLineGeo([.. _path]);
    }

    public override void Undo()
    {
        if (_markId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(LineAction)} mark id is null");
        }

        DocumentService.Current.TryRemoveMark(DocumentId, LayerUId, (ulong)_markId);
        DocumentService.Current.DeselectMark(DocumentId, (ulong)_markId);
    }

    public bool AddPoint(Avalonia.Point position)
    {
        var point = new Point(position.X, position.Y);
        if (_path.LastOrDefault() != point)
        {
            _path.Add(point);
            return true;
        }

        return false;
    }
}