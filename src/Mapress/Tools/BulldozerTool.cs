using System;
using Avalonia;
using Mapress.Actions;
using Mapress.Common;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BulldozerTool : BrushToolBase<BulldozerAction>
{
    public const string ToolKey = "Bulldozer";

    public override string DetailedTip => $"{ToolTip}. Press ((SHIFT) + [) or ((SHIFT) + ]) to decrease/increase brush size.";

    private double _sum = 0;
    private double _computePixelCount = 0;

    [Reactive] private double _force = 0.1;

    public BulldozerTool() : base(
        ToolKey,
        ToolKind.Raster,
        MaterialIconKind.Bulldozer,
        "Smooth the topo data"
    )
    {
        Brush.Hardness = 0.5;

        _preCompute = true;
    }

    protected override BulldozerAction NewAction(Backend.VecRaw raw)
    {
        return new BulldozerAction("Bulldozer")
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

        return (_sum / _computePixelCount - buffer[index]) * force;
    }

    protected override void PreCompute(Span<double> buffer, int index)
    {
        _sum += buffer[index];
        _computePixelCount += 1;
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        base.OnPointerUp(e, data);

        _sum = 0;
        _computePixelCount = 0;
    }
}