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

public abstract partial class BrushToolBaseWithoutGeneric(
    string name,
    ToolKind kind,
    MaterialIconKind icon,
    string toolTip
) : ToolWithChangingCursorBase(
    name,
    kind,
    RequestedData.RasterW,
    icon,
    toolTip
)
{
    [Reactive] protected double _size = 10;

    public override string CursorKey
    {
        get
        {
            if (CursorNeedReticle)
            {
                return Name + "Reticle";
            }
            return Name + "NoReticle";
        }
    }

    public void SetReticle(bool needReticle)
    {
        CursorNeedReticle = needReticle;
    }
}

public abstract partial class BrushToolBase<T> : BrushToolBaseWithoutGeneric
    where T : BrushActionBase
{
    private Backend.VecRaw? _raw;

    private ushort _width;
    private ushort _height;

    private Point? _lastMousePosition;
    private readonly HashSet<Point> _visitedPoints = [];

    protected T? _action;
    protected bool _isPrimary;
    protected bool _preCompute = false;

    public Brush.Brush Brush = new();

    public override string DetailedTip => $"{ToolTip}. Press (Shift+)[/] to decrease/increase brush size.";

    [Reactive] private bool _incremental = true;

    protected abstract T NewAction(Backend.VecRaw raw);

    protected abstract double Plot(Span<double> buffer, int index, double force);

    protected virtual void PreCompute(Span<double> buffer, int index) { }

    public BrushToolBase(
        string name,
        ToolKind kind,
        MaterialIconKind icon,
        string toolTip
    ) : base(
        name,
        kind,
        icon,
        toolTip
    )
    {
        CursorNeedReticle = false;
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        switch (key)
        {
            case Key.OemCloseBrackets:
                if (modifiers.HasFlag(KeyModifiers.Shift))
                {
                    Size += 10;
                }
                else
                {
                    Size += 1;
                }
                break;
            case Key.OemOpenBrackets:
                if (modifiers.HasFlag(KeyModifiers.Shift))
                {
                    Size -= 10;
                }
                else
                {
                    Size -= 1;
                }
                break;
        }
    }

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        if (_raw is null || data.Raster is null)
        {
            return;
        }

        var buffer = Utils.GenerateSpan<double>(_raw);
        Apply(e.Position, data.Raster, buffer);

        _lastMousePosition = e.Position;
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        _isPrimary = e.IsPrimary;

        _raw = data.Raster?.TryRasterRaw();
        _lastMousePosition = e.Position;
        if (_raw is null || data.Raster is null)
        {
            return;
        }

        var document = DocumentService.Current.Get(data.Raster.DocumentId)!;
        _width = document.Width;
        _height = document.Height;

        _action = NewAction(_raw);

        var buffer = Utils.GenerateSpan<double>(_raw);
        Apply(e.Position, data.Raster, buffer);
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _raw = null;
        _lastMousePosition = null;
        _visitedPoints.Clear();

        _action = null;
        _isPrimary = false;
    }

    private void Apply(Point position, RasterLayerModel data, Span<double> buffer)
    {
        if (_action is null || _lastMousePosition is null)
        {
            return;
        }

        long startTime = System.Diagnostics.Stopwatch.GetTimestamp();

        var modified = false;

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

        TimeSpan elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
        // Serilog.Log.Debug($"exec: {elapsed.TotalMilliseconds} ms");
    }
}