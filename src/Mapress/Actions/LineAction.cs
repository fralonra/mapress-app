using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class LineAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public ulong? LayerId;
    public ulong? MarkId;
    public ulong? SymbolId;
    public Guid? SymbolSetId;

    private Mark? _mark;

    private Point[]? _originalPath;
    private List<Point> _path = [];

    public override void Execute()
    {
        if (MarkId is null)
        {
            if (LayerId is not ulong layerId)
            {
                throw new ApplicationException("LayerId must be specified when creating a new line");
            }

            var document = DocumentService.Current.Get(DocumentId)!;

            MarkId = document.TryNewLine(layerId, []) ??
                throw new ApplicationException("Failed to add new line mark");

            _mark = document.TryGetMark((ulong)MarkId) ??
                throw new ApplicationException($"Cannot find line mark {MarkId}");

            if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
            {
                _mark?.SetSymbolRef(symbolSet.ToString(), symbol);
            }
            _mark?.NewLabel();
            _mark?.GetLabel()?.SetText($"Mark {MarkId}");

            LayerService.Current.RegisterMark(DocumentId, layerId, _mark!);
            DocumentService.Current.DeselecAllMarks(DocumentId);
            DocumentService.Current.SelectMark(DocumentId, (ulong)MarkId);
        }
        else _mark ??= MarkService.Current.Get(DocumentId, (ulong)MarkId)?.Data ??
                throw new ApplicationException($"Cannot find line mark {MarkId}");

        _mark?.SetLineGeo([.. _path]);
    }

    public override void Undo()
    {
        if (MarkId is null || _mark is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(LineAction)} mark id is null");
        }

        if (_originalPath is null)
        {
            if (LayerId is not ulong layerId)
            {
                throw new ApplicationException("LayerId must be specified when creating a new line");
            }

            DocumentService.Current.TryRemoveMark(DocumentId, layerId, (ulong)MarkId);
            DocumentService.Current.DeselectMark(DocumentId, (ulong)MarkId);

            MarkId = null;
        }
        else
        {
            _mark.SetLineGeo(_originalPath);
        }

        _mark = null;
    }

    public bool AppendPoint(Avalonia.Point position)
    {
        // We need to know the actual node count
        // before setting insertion index
        SetOriginalIfNeeded();

        return InsertPoint(_path.Count, position);
    }

    public bool InsertPoint(int index, Avalonia.Point position)
    {
        SetOriginalIfNeeded();

        var point = new Point(position.X, position.Y);
        _path.Insert(index, point);

        return true;
    }

    public bool PrependPoint(Avalonia.Point position)
    {
        return InsertPoint(0, position);
    }

    public bool RemovePoint(int index)
    {
        SetOriginalIfNeeded();

        if (_path.Count < 2)
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        _path.RemoveAt(index);
        while (_path.Count < 2)
        {
            _path.Add(_path.First());
        }

        return true;
    }

    private void SetOriginalIfNeeded()
    {
        if (MarkId is null && LayerId is null)
        {
            throw new ApplicationException("LayerId must be specified when creating a new line");
        }

        if (MarkId is ulong markId)
        {
            if (_mark is not null)
            {
                return;
            }

            var mark = MarkService.Current.Get(DocumentId, markId) ??
                throw new ApplicationException($"Cannot find line mark {markId}");
            if (mark is not LineMarkModel model)
            {
                throw new ApplicationException($"Mark {markId} is not a line");
            }

            _mark = model.Data;
            _originalPath = model.Path;
            _path = [.. _originalPath];
        }
    }
}