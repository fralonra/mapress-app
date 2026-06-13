using System;
using Avalonia.Input;
using Mapress.Actions;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BulldozerTool : BrushToolBase<BulldozerAction>
{
    public static string ToolKey = "Bulldozer";

    [Reactive] private double _force = 0.1;

    public BulldozerTool() : base(
        ToolKey,
        ToolKind.Raster,
        MaterialIconKind.Bulldozer,
        "Smooth the topo data"
    )
    {
        Brush.Hardness = 0.5;
    }

    protected override BulldozerAction NewAction(ToolData data)
    {
        return new BulldozerAction("Bulldozer", data);
    }

    protected override double Plot(Span<double> buffer, int index, double force)
    {
        if (force == 0)
        {
            return 0;
        }

        // double value;
        // if (Mode == BulldozerMode.Depress)
        // {
        //     value = buffer[index] - Offset * force;
        // }
        // else
        // {
        //     value = buffer[index] + Offset * force;
        // }

        // value = Math.Clamp(value, Min ?? double.MinValue, Max ?? double.MaxValue);
        // if (buffer[index] == value)
        // {
        //     return 0;
        // }

        // return value - buffer[index];
        return 0;
    }
}