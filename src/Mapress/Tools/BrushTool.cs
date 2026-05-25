using System;
using Avalonia;
using Avalonia.Input;
using Mapress.Backend;
using Mapress.Models;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : ToolBase
{
    private VecRaw? _data;

    [Reactive] private double _value = 0;
    [Reactive] private double _size = 10;

    public BrushTool() : base(
        "Brush",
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

        return false;
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_data is null || data.Canvas is null)
        {
            return false;
        }

        var buffer = GenerateSpan(_data);
        return Apply(position, data.Canvas, buffer);
    }

    private bool Apply(Point position, CanvasModel canvas, Span<double> buffer)
    {
        var modified = false;

        for (int i = 0; i < _size; i++)
        {
            for (int j = 0; j < _size; j++)
            {
                var x = position.X + i - _size * 0.5;
                var y = position.Y + j - _size * 0.5;
                if (!canvas.IsPointInsidePaper(new Point(x, y)))
                {
                    continue;
                }

                var index = (int)(Math.Floor(y) * canvas.Paper.Width + x);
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