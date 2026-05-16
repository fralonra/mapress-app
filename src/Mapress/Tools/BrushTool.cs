using Avalonia;
using Avalonia.Input;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : ToolBase
{
    [Reactive] private bool _fixedMode = false;
    [Reactive] private double _fixedValue = 0;
    [Reactive] private bool _incremental = false;
    [Reactive] private double _size = 10;

    public BrushTool() : base(
        "Brush",
        ToolKind.Raster,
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

    public override void OnMotion(Point position, ToolData data)
    {
        Serilog.Log.Information("BrushTool motion at {Position}", position);
    }
}