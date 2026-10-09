using System;
using System.Collections.Generic;
using System.Numerics;
using Avalonia;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Algorithm;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public abstract partial class BrushToolBase<T>(
    string name,
    ToolKind kind,
    MaterialIconKind icon,
    string toolTip
) : ToolBase(
    name,
    kind,
    RequestedData.RasterW,
    icon,
    toolTip
) where T : BrushActionBase
{
    private Backend.VecRaw? _raw;

    private ushort _width;
    private ushort _height;

    private Point? _lastMousePosition;
    private HashSet<Point> _visitedPoints = [];

    protected T? _action;
    protected bool _preCompute = false;

    public Brush.Brush Brush = new();

    [Reactive] protected bool _incremental = true;
    [Reactive] protected double _size = 10;

    protected abstract T NewAction(Backend.VecRaw raw);

    protected abstract double Plot(Span<double> buffer, int index, double force);

    protected virtual void PreCompute(Span<double> buffer, int index) { }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        // TODO: fix
        if (modifiers.HasFlag(KeyModifiers.Control))
        {
            switch (key)
            {
                case Key.OemMinus:
                    Size -= 10;
                    break;
                case Key.OemPlus:
                    Size += 10;
                    break;
            }
        }
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_raw is null || data.Raster is null)
        {
            return false;
        }

        var buffer = Utils.GenerateSpan<double>(_raw);
        var redrawn = Apply(position, data.Raster, buffer);

        _lastMousePosition = position;
        return redrawn;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _raw = data.Raster?.TryRasterRaw();
        _lastMousePosition = position;
        if (_raw is null || data.Raster is null)
        {
            return false;
        }

        var document = DocumentService.Current.Get(data.Raster.DocumentId)!;
        _width = document.Width;
        _height = document.Height;

        _action = NewAction(_raw);

        var buffer = Utils.GenerateSpan<double>(_raw);
        return Apply(position, data.Raster, buffer);
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _raw = null;
        _lastMousePosition = null;
        _visitedPoints.Clear();

        _action = null;

        return false;
    }

    private bool Apply(Point position, RasterLayerModel data, Span<double> buffer)
    {
        var modified = false;
        if (_action is null || _lastMousePosition is null)
        {
            return modified;
        }

        var lastPosition = _lastMousePosition.Value;
        var halfSize = Size * 0.5;

        var minX = (int)Math.Max(0, Math.Min(lastPosition.X, position.X) - halfSize);
        var maxX = (int)Math.Min(_width - 1, Math.Max(lastPosition.X, position.X) + halfSize);
        var minY = (int)Math.Max(0, Math.Min(lastPosition.Y, position.Y) - halfSize);
        var maxY = (int)Math.Min(_height - 1, Math.Max(lastPosition.Y, position.Y) + halfSize);

        var segmentA = new Vector2((float)lastPosition.X, (float)lastPosition.Y);
        var segmentB = new Vector2((float)position.X, (float)position.Y);

        if (_preCompute)
        {
            for (var x = minX; x <= maxX; x++)
            {
                for (var y = minY; y <= maxY; y++)
                {
                    PreCompute(buffer, y * _width + x);
                }
            }
        }

        for (var x = minX; x <= maxX; x++)
        {
            for (var y = minY; y <= maxY; y++)
            {
                var point = new Point(x, y);
                if (!Incremental && _visitedPoints.Contains(point))
                {
                    continue;
                }

                var closestPoint = GeoUtils.GetClosestPointOnSegment(new(x, y), segmentA, segmentB);
                var centerPoint = new Point(closestPoint.X, closestPoint.Y);

                var dx = x - centerPoint.X;
                var dy = y - centerPoint.Y;
                if (Math.Abs(dx) > halfSize || Math.Abs(dy) > halfSize)
                {
                    continue;
                }

                var relativePosition = new Vector2((float)(dx / Size), (float)(dy / Size)
                );
                var force = Brush.Force(relativePosition);
                var index = y * _width + x;

                var diff = Plot(buffer, index, force);
                if (diff == 0)
                {
                    continue;
                }

                modified = true;
                _action.SetDiff(index, diff);
                if (!Incremental)
                {
                    _visitedPoints.Add(point);
                }
            }
        }

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(_action);
        }

        return modified;
    }
}