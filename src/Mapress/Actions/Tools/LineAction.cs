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
    public ulong? MarkId;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    private Mark? _mark;

    private readonly List<Point> _backNodes = [];
    private readonly List<Point> _frontNodes = [];
    private Point[]? _originalPath;
    private LinkedList<Point> _path = [];

    public override void Execute()
    {
        if (_mark is null)
        {
            var createMode = MarkId is null;

            var document = DocumentService.Current.Get(DocumentId)!;

            MarkId ??= document.TryNewLine(LayerId, []) ??
                throw new ApplicationException("Failed to add new line mark");

            _mark = document.TryGetMark((ulong)MarkId) ??
                throw new ApplicationException($"Cannot find line mark {MarkId}");

            if (createMode)
            {
                if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
                {
                    _mark?.SetSymbolRef(symbolSet.ToString(), symbol);
                }
                _mark?.NewLabel();
                _mark?.GetLabel()?.SetText($"Mark {MarkId}");

                DocumentService.Current.RegisterMark(DocumentId, LayerUId, _mark!);
                DocumentService.Current.DeselecAllMarks(DocumentId);
                DocumentService.Current.SelectMark(DocumentId, (ulong)MarkId);
            }
            else
            {
                _originalPath = _mark.GetLineGeo();

                _path = new LinkedList<Point>(_originalPath);
                foreach (var node in _frontNodes)
                {
                    _path.AddFirst(node);
                }
                foreach (var node in _backNodes)
                {
                    _path.AddLast(node);
                }
            }
        }

        _mark?.SetLineGeo([.. _path]);
    }

    public override void Undo()
    {
        if (MarkId is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(LineAction)} mark id is null");
        }

        if (_originalPath is null)
        {
            DocumentService.Current.TryRemoveMark(DocumentId, LayerUId, (ulong)MarkId);
            DocumentService.Current.DeselectMark(DocumentId, (ulong)MarkId);

            MarkId = null;
        }
        else
        {
            _mark = DocumentService.Current.Get(DocumentId)!
                .TryGetMark((ulong)MarkId) ??
                    throw new ApplicationException($"Cannot find line mark {MarkId}");
            _mark.SetLineGeo(_originalPath);
        }

        _mark = null;
    }

    public bool AppendPoint(Avalonia.Point position)
    {
        var point = new Point(position.X, position.Y);
        if (_path.LastOrDefault() != point)
        {
            _path.AddLast(point);
            _backNodes.Add(point);
            return true;
        }

        return false;
    }

    public bool PrependPoint(Avalonia.Point position)
    {
        var point = new Point(position.X, position.Y);
        if (_path.FirstOrDefault() != point)
        {
            _path.AddFirst(point);
            _frontNodes.Add(point);
            return true;
        }

        return false;
    }
}