using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Timers;
using Avalonia;
using Avalonia.Input;
using Avalonia.Threading;
using Mapress.Actions;
using Mapress.Algorithm;
using Mapress.Common;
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

    [Reactive] protected double _size = 10;

    public void SetReticle(bool needReticle)
    {
        CursorNeedReticle = needReticle;
    }
}

public abstract partial class BrushToolBase<T> : BrushToolBaseWithoutGeneric
    where T : BrushActionBase
{
    public override string DetailedTip => $"{ToolTip}. Press ((SHIFT) + [) or ((SHIFT) + ]) to decrease/increase brush size.";

    private Backend.VecRaw? _raw;

    private readonly DispatcherTimer? _pileUpTimer;
    private readonly Timer? _waitForPileUpTimer;

    private ushort _width;
    private ushort _height;

    private bool _isPilingUp;

    private Point? _lastMousePosition;
    private readonly Dictionary<Point, (long, double)?> _visitedPoints = [];

    protected T? _action;
    protected virtual bool _isPileUpTool => false;
    protected bool _isPrimary;
    protected bool _preCompute;

    public Brush.Brush Brush = new();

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

        if (_isPileUpTool)
        {
            _pileUpTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _pileUpTimer.Tick += OnPileUp;

            _waitForPileUpTimer = new Timer(TimeSpan.FromSeconds(1));
            _waitForPileUpTimer.Elapsed += OnPileUpEnabled;
        }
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

        _waitForPileUpTimer?.Stop();
        if (_isPileUpTool && _isPilingUp)
        {
            DisablePilingUp();
        }

        var buffer = Utils.GenerateSpan<double>(_raw);
        Apply(e.Position, buffer);

        _lastMousePosition = e.Position;

        _waitForPileUpTimer?.Start();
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
        Apply(e.Position, buffer);

        _waitForPileUpTimer?.Start();
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _raw = null;
        _lastMousePosition = null;

        _visitedPoints.Clear();

        _waitForPileUpTimer?.Stop();
        if (_isPileUpTool && _isPilingUp)
        {
            DisablePilingUp();
        }

        _action = null;
        _isPrimary = false;
    }

    private void Apply(Point position, Span<double> buffer)
    {
        if (_action is null || _lastMousePosition is null)
        {
            return;
        }

        long startTime = Stopwatch.GetTimestamp();

        var modified = false;

        var lastPosition = _lastMousePosition.Value;
        var halfSize = Size * 0.5;

        var minX = (int)Math.Max(0, Math.Min(lastPosition.X, position.X) - halfSize);
        var maxX = (int)Math.Min(_width - 1, Math.Max(lastPosition.X, position.X) + halfSize);
        var minY = (int)Math.Max(0, Math.Min(lastPosition.Y, position.Y) - halfSize);
        var maxY = (int)Math.Min(_height - 1, Math.Max(lastPosition.Y, position.Y) + halfSize);

        var segmentA = new Vector2((float)lastPosition.X, (float)lastPosition.Y);
        var segmentB = new Vector2((float)position.X, (float)position.Y);

        // TODO: fix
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
                if (_isPileUpTool && !_isPilingUp && !Incremental)
                {
                    continue;
                }

                var point = new Point(x, y);
                var hasVisited = _visitedPoints.GetValueOrDefault(point);

                var now = Stopwatch.GetTimestamp();
                var lastVisitTime = hasVisited?.Item1 ?? now;
                var appliedForce = hasVisited?.Item2 ?? 0;

                var closestPoint = GeoUtils.GetClosestPointOnSegment(new(x, y), segmentA, segmentB);

                var dx = x - closestPoint.X;
                var dy = y - closestPoint.Y;
                if (Math.Abs(dx) > halfSize || Math.Abs(dy) > halfSize)
                {
                    continue;
                }

                var relativePosition = new Vector2((float)(dx / Size), (float)(dy / Size)
                );
                var force = Brush.Force(relativePosition);

                double calculatedForce;
                if (_isPileUpTool)
                {
                    if (!_isPilingUp &&
                        Stopwatch.GetElapsedTime(lastVisitTime).TotalMilliseconds < 800)
                    {
                        calculatedForce = force - appliedForce;
                    }
                    else
                    {
                        calculatedForce = force;
                    }
                }
                else
                {
                    calculatedForce = Math.Max(force, appliedForce);
                }

                if (calculatedForce <= 0)
                {
                    continue;
                }

                var index = y * _width + x;
                var diff = Plot(buffer, index, calculatedForce);
                if (diff == 0)
                {
                    continue;
                }

                modified = true;
                _action.SetDiff(index, diff);

                _visitedPoints[point] = (now, force);
            }
        }

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(_action);
        }

        TimeSpan elapsed = Stopwatch.GetElapsedTime(startTime);
        Serilog.Log.Debug($"exec: {elapsed.TotalMilliseconds} ms");
    }

    private void ApplyPileUp()
    {
        if (!_isPileUpTool || _raw is null || _lastMousePosition is not Point position)
        {
            return;
        }

        var buffer = Utils.GenerateSpan<double>(_raw);
        Apply(position, buffer);
    }

    private void EnablePilingUp()
    {
        if (!_isPileUpTool)
        {
            return;
        }

        _isPilingUp = true;

        ApplyPileUp();
        _pileUpTimer?.Start();
    }

    private void DisablePilingUp()
    {
        if (!_isPileUpTool)
        {
            return;
        }

        _pileUpTimer?.Stop();

        _isPilingUp = false;
    }

    private void OnPileUp(object? sender, EventArgs e)
    {
        ApplyPileUp();
    }

    private void OnPileUpEnabled(object? sender, EventArgs e)
    {
        EnablePilingUp();
    }
}