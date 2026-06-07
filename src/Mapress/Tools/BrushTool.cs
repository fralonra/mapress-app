using System;
using Mapress.Actions;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : BrushToolBase<BrushAction>
{
    public static string ToolKey = "Brush";

    [Reactive] private double _value = 0;

    public BrushTool() : base(
        ToolKey,
        ToolKind.Raster,
        MaterialIconKind.Brush,
        "Paint topo using a brush"
    )
    {
        Brush.Hardness = 0.5;
    }

    protected override BrushAction NewAction(ToolData data)
    {
        return new BrushAction("Brush", data);
    }

    protected override double Plot(Span<double> buffer, int index, double force)
    {
        if (force == 0)
        {
            return 0;
        }

        var value = Value * Math.Clamp(force, 0, 1);
        if (buffer[index] == value)
        {
            return 0;
        }

        return value - buffer[index];
    }
}