using System;
using Avalonia;
using Avalonia.Input;
using Mapress.Backend;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : ToolBase
{
    private VecRaw? _data;

    [Reactive] private bool _fixedMode = false;
    [Reactive] private double _fixedValue = 0;
    [Reactive] private bool _incremental = false;
    [Reactive] private double _size = 10;

    public BrushTool() : base(
        "Brush",
        ToolKind.Raster,
        RequestedData.Raster,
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

    public override void OnPointerDown(Point position, ToolData data)
    {
        _data = data.RasterData;
        if (_data is null)
        {
            return;
        }
    }

    public override void OnPointerUp(Point position, ToolData data)
    {
        _data = null;
    }

    public override void OnMotion(Point position, ToolData data)
    {
        if (_data is null)
        {
            return;
        }

        var buffer = GenerateSpan(_data);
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