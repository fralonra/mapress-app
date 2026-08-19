using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class BlockAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public ulong? InteriorIndex;
    public bool IsInteriorMode;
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
                throw new ApplicationException("LayerId must be specified when creating a new block");
            }

            var document = DocumentService.Current.Get(DocumentId)!;

            MarkId = document.TryNewBlock(layerId, []) ??
                throw new ApplicationException("Failed to add new block mark");

            _mark = document.TryGetMark((ulong)MarkId) ??
                throw new ApplicationException($"Cannot find block mark {MarkId}");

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
                throw new ApplicationException($"Cannot find block mark {MarkId}");

        if (IsInteriorMode)
        {
            if (InteriorIndex is ulong index)
            {
                _mark?.SetBlockInterior(index, [.. _path]);
            }
            else
            {
                InteriorIndex = _mark?.GetBlockInteriorCount();
                _mark?.AddBlockInterior([.. _path]);
            }
        }
        else
        {
            _mark?.SetBlockExterior([.. _path]);
        }
    }

    public override void Undo()
    {
        if (MarkId is null || _mark is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(BlockAction)} mark id is null");
        }

        if (!IsInteriorMode)
        {
            if (_originalPath is null)
            {
                if (LayerId is not ulong layerId)
                {
                    throw new ApplicationException("LayerId must be specified when creating a new block");
                }

                DocumentService.Current.TryRemoveMark(DocumentId, layerId, (ulong)MarkId);
                DocumentService.Current.DeselectMark(DocumentId, (ulong)MarkId);

                MarkId = null;
            }
            else
            {
                _mark?.SetBlockExterior([.. _originalPath]);
            }
        }
        else
        {
            if (InteriorIndex is ulong index)
            {
                if (_originalPath is null)
                {
                    _mark?.RemoveBlockInterior(index);
                    InteriorIndex = null;
                }
                else
                {
                    _mark?.SetBlockInterior(index, [.. _originalPath]);
                }
            }
            else
            {
                throw new ApplicationException("InteriorIndex must be specified when removing an interior");
            }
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

    public bool RemovePoint(int index)
    {
        SetOriginalIfNeeded();

        if (_path.Count < 3)
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        _path.RemoveAt(index);
        while (_path.Count < 3)
        {
            _path.Add(_path.First());
        }

        return true;
    }

    private void SetOriginalIfNeeded()
    {
        if (MarkId is null && LayerId is null)
        {
            throw new ApplicationException("LayerId must be specified when creating a new block");
        }

        if (MarkId is ulong markId)
        {
            if (_mark is not null)
            {
                return;
            }

            var mark = MarkService.Current.Get(DocumentId, markId) ??
                throw new ApplicationException($"Cannot find block mark {markId}");
            if (mark is not BlockMarkModel model)
            {
                throw new ApplicationException($"Mark {markId} is not a block");
            }

            _mark = model.Data;
            if (IsInteriorMode)
            {
                if (InteriorIndex is ulong index)
                {
                    _originalPath = model.TryGetInterior(index);
                    _path = [.. _originalPath];
                }
                else
                {
                    _originalPath = null;
                }
            }
            else
            {
                _originalPath = model.Exterior;
                _path = [.. _originalPath];
            }
        }
    }
}