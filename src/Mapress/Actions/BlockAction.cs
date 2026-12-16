using System;
using System.Collections.Generic;
using System.Linq;
using Mapress.Algorithm;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;

namespace Mapress.Actions;

public sealed class BlockAction(string label) : ActionBase(label)
{
    private Mark? _mark;

    private Point[]? _originalExterior;
    private List<Point>? _pendingExterior;

    private readonly Dictionary<ulong, Point[]> _originalInterirors = [];
    private readonly Dictionary<ulong, List<Point>> _pendingInterirors = [];

    public required Guid DocumentId;
    public ulong? LayerId;
    public ulong? MarkId;
    public ulong? SymbolId;
    public Guid? SymbolSetId;
    public bool ForceDisableAutoSimplify;

    public override void Execute()
    {
        if (MarkId is null)
        {
            if (LayerId is not ulong layerId)
            {
                throw new ApplicationException("LayerId must be specified when creating a new block");
            }

            var document = DocumentService.Current.Get(DocumentId)!;

            MarkId = document.TryNewBlock(layerId, []);

            _mark = document.TryGetMark((ulong)MarkId);
            if (SymbolSetId is Guid symbolSet && SymbolId is ulong symbol)
            {
                _mark?.SetSymbolRef(symbolSet.ToString(), symbol);
            }

            if (BlockTool.AddLabelToNewMark)
            {
                _mark?.NewLabel();
                _mark?.GetLabel()?.SetText($"Mark {MarkId}");
            }

            LayerService.Current.RegisterMark(DocumentId, layerId, _mark!);
            DocumentService.Current.DeselectAllMarks(DocumentId);
            DocumentService.Current.SelectMark(DocumentId, (ulong)MarkId);
        }
        else _mark ??= MarkService.Current.Get(DocumentId, (ulong)MarkId)?.Data ??
                throw new ApplicationException($"Cannot find block mark {MarkId}");

        if (_pendingExterior is not null)
        {
            while (_pendingExterior!.Count < 3)
            {
                var lastPoint = _pendingExterior.LastOrDefault();
                if (lastPoint is null)
                {
                    _pendingExterior.Add(_originalExterior!.Last());
                }
                else
                {
                    _pendingExterior.Add(lastPoint);
                }
            }

            if (!ForceDisableAutoSimplify && SettingService.Current.Settings.AutoSimplifyPaths)
            {
                (double, double)[] path = [.. _pendingExterior.Select(point => (point.X, point.Y))];
                var simplified = RamerDouglasPeucker.Simplify(
                    new ReadOnlySpan<(double, double)>(path),
                    SettingService.Current.Settings.AutoSimplifyEpsilon
                );

                if (simplified is not null)
                {
                    _pendingExterior = [.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))];
                }
            }

            _mark?.SetBlockExterior([.. _pendingExterior]);
        }

        foreach (var interior in _pendingInterirors)
        {
            while (interior.Value.Count < 3)
            {
                var lastPoint = interior.Value.LastOrDefault();
                if (lastPoint is null)
                {
                    interior.Value.Add(_originalInterirors[interior.Key].Last());
                }
                else
                {
                    interior.Value.Add(lastPoint);
                }
            }

            var interiorPath = interior.Value;
            if (!ForceDisableAutoSimplify && SettingService.Current.Settings.AutoSimplifyPaths)
            {
                (double, double)[] path = [.. interior.Value.Select(point => (point.X, point.Y))];
                var simplified = RamerDouglasPeucker.Simplify(
                    new ReadOnlySpan<(double, double)>(path),
                    SettingService.Current.Settings.AutoSimplifyEpsilon
                );

                if (simplified is not null)
                {
                    interiorPath = [.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))];
                    _pendingInterirors[interior.Key] = interiorPath;
                }
            }

            if (_originalInterirors.ContainsKey(interior.Key))
            {
                _mark?.SetBlockInterior(interior.Key, [.. interiorPath]);
            }
            else
            {
                _mark?.AddBlockInterior([.. interiorPath]);
            }
        }
    }

    public override void Undo()
    {
        if (MarkId is null || _mark is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(BlockAction)} mark id is null");
        }

        if (_originalExterior is null)
        {
            if (_pendingInterirors.Keys.Count == 0)
            {
                if (LayerId is not ulong layerId)
                {
                    throw new ApplicationException("LayerId must be specified when creating a new block");
                }

                DocumentService.Current.TryRemoveMark(DocumentId, layerId, (ulong)MarkId);

                MarkId = null;
            }
        }
        else
        {
            _mark?.SetBlockExterior([.. _originalExterior]);
        }

        foreach (var interior in _originalInterirors)
        {
            _mark?.SetBlockInterior(interior.Key, [.. interior.Value]);
        }

        var indexes = _pendingInterirors.Keys.ToList();
        indexes.Sort();
        indexes.Reverse();
        foreach (var interiorIndex in indexes)
        {
            if (_originalInterirors.ContainsKey(interiorIndex))
            {
                continue;
            }

            _mark?.RemoveBlockInterior(interiorIndex);
        }

        _mark = null;
    }

    public void AppendPoint(Avalonia.Point position)
    {
        InsertPoint(_pendingExterior?.Count ?? 0, position);
    }

    public void AppendInteriorPoint(ulong interiorIndex, Avalonia.Point position)
    {
        InsertInteriorPoint(
           interiorIndex,
           _pendingInterirors.GetValueOrDefault(interiorIndex)?.Count ?? 0,
           position
       );
    }

    public void InsertPoint(int index, Avalonia.Point position)
    {
        SetOriginalExteriorIfNeeded();

        // TODO: duplacte check
        var point = new Point(position.X, position.Y);
        _pendingExterior ??= [];
        _pendingExterior.Insert(index, point);
    }

    public void InsertInteriorPoint(ulong interiorIndex, int index, Avalonia.Point position)
    {
        SetOriginalInteriorIfNeeded(interiorIndex);

        var point = new Point(position.X, position.Y);
        _pendingInterirors[interiorIndex].Insert(index, point);
    }

    public bool IsValid()
    {
        return _pendingExterior?.Count > 2 ||
            _pendingInterirors.Values.All(x => x.Count > 2);
    }

    public bool RemovePoint(int index)
    {
        SetOriginalExteriorIfNeeded();

        _pendingExterior!.RemoveAt(index);
        return true;
    }

    public bool RemoveInteriorPoint(ulong interiorIndex, int index)
    {
        SetOriginalInteriorIfNeeded(interiorIndex);

        _pendingInterirors[interiorIndex].RemoveAt(index);
        return true;
    }

    private void SetOriginalExteriorIfNeeded()
    {
        if (MarkId is null && LayerId is null)
        {
            throw new ApplicationException("LayerId must be specified when creating a new block");
        }

        if (MarkId is ulong markId)
        {
            if (_mark is null)
            {
                var mark = MarkService.Current.Get(DocumentId, markId) ??
                    throw new ApplicationException($"Cannot find block mark {markId}");
                if (mark is not BlockMarkModel model)
                {
                    throw new ApplicationException($"Mark {markId} is not a block");
                }

                _mark = model.Data;
            }

            if (_pendingExterior is null)
            {
                _originalExterior = _mark.GetBlockExterior();
                _pendingExterior = [.. _originalExterior];
            }
        }
    }

    private void SetOriginalInteriorIfNeeded(ulong interiorIndex)
    {
        if (MarkId is null)
        {
            throw new ApplicationException("MarkId must be specified when creating a block interior");
        }

        if (MarkId is ulong markId)
        {
            if (_mark is null)
            {
                var mark = MarkService.Current.Get(DocumentId, markId) ??
                    throw new ApplicationException($"Cannot find block mark {markId}");
                if (mark is not BlockMarkModel model)
                {
                    throw new ApplicationException($"Mark {markId} is not a block");
                }

                _mark = model.Data;
            }

            if (!_pendingInterirors.ContainsKey(interiorIndex))
            {
                var interiorCount = _mark.GetBlockInteriorCount();
                if (interiorIndex < interiorCount)
                {
                    var path = _mark.GetBlockInterior(interiorIndex);
                    if (path is not null)
                    {
                        _originalInterirors[interiorIndex] = path;
                        _pendingInterirors[interiorIndex] = [.. path];
                        return;
                    }
                }

                _pendingInterirors[interiorIndex] = [];
            }
        }
    }
}