using System;
using Mapress.Actions;
using Mapress.Backend;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BrushTool : BrushToolBase<BrushAction>
{
    public const string ToolKey = "Brush";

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

    protected override BrushAction NewAction(VecRaw raw)
    {
        return new BrushAction("Brush")
        {
            Raw = raw
        };
    }

    protected override double Plot(Span<double> buffer, int index, double force)
    {
        if (force == 0)
        {
            return 0;
        }

        if (buffer[index] == Value)
        {
            return 0;
        }

        return Value - buffer[index];
    }
}