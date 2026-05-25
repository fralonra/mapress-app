using System;
using System.Numerics;
using Avalonia;
using Avalonia.Input;
using Mapress.Algorithm;
using Mapress.Backend;
using Mapress.Models;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : ToolBase
{
    public static string ToolKey = "Brush";

    private VecRaw? _data;

    private Point? _lastMousePosition;

    [Reactive] private double _size = 10;
    [Reactive] private double _value = 0;

    public BrushTool() : base(
        ToolKey,
        ToolKind.Raster,
        RequestedData.Canvas | RequestedData.Raster,
        MaterialIconKind.Brush,
        "Paint topo using a brush"
    )
    {
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (modifiers.HasFlag(KeyModifiers.Control))
        {
            switch (key)
            {
                case Key.OemMinus:
                    break;
                case Key.OemPlus:
                    break;
            }
        }
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _data = data.RasterData;
        _lastMousePosition = position;
        if (_data is null || data.Canvas is null)
        {
            return false;
        }

        var buffer = GenerateSpan(_data);
        return Apply(position, data.Canvas, buffer);
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _data = null;
        _lastMousePosition = null;

        return false;
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_data is null || data.Canvas is null)
        {
            return false;
        }

        var buffer = GenerateSpan(_data);
        var redrawn = Apply(position, data.Canvas, buffer);

        _lastMousePosition = position;
        return redrawn;
    }

    private bool Apply(Point position, CanvasModel canvas, Span<double> buffer)
    {
        var modified = false;

        var lastPosition = (Point)_lastMousePosition!;
        var halfSize = _size * 0.5;

        var width = canvas.Paper.Width;
        var height = canvas.Paper.Height;

        var minX = (int)Math.Max(0, Math.Min(lastPosition.X, position.X) - halfSize);
        var maxX = (int)Math.Min(width, Math.Max(lastPosition.X, position.X) + halfSize);
        var minY = (int)Math.Max(0, Math.Min(lastPosition.Y, position.Y) - halfSize);
        var maxY = (int)Math.Min(height, Math.Max(lastPosition.Y, position.Y) + halfSize);

        var segmentA = new Vector2((float)lastPosition.X, (float)lastPosition.Y);
        var segmentB = new Vector2((float)position.X, (float)position.Y);

        for (var x = minX; x < maxX; x++)
        {
            for (var y = minY; y < maxY; y++)
            {
                var closestPoint = GeoUtils.GetClosestPointOnSegment(new(x, y), segmentA, segmentB);
                var centerPoint = new Point(closestPoint.X, closestPoint.Y);
                if (Math.Abs(x - centerPoint.X) > halfSize || Math.Abs(y - centerPoint.Y) > halfSize)
                {
                    continue;
                }

                // TODO: pattern drawing
                var index = (int)(y * width + x);
                if (buffer[index] == Value)
                {
                    continue;
                }

                buffer[index] = Value;
                modified = true;
            }
        }

        return modified;
    }

    private Span<double> GenerateSpan(VecRaw raw)
    {
        unsafe
        {
            byte* ptr = (byte*)raw.addr;
            int length = (int)raw.len;

            return new Span<double>(ptr, length);
        }
    }
}