using System;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Backend;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public enum SculptMode
{
    Depress,
    Elevate
}

public sealed partial class SculptTool : BrushToolBase<SculptAction>
{
    public const string ToolKey = "Sculpt";

    public override string DetailedTip => $"{ToolTip}. Right click to change direction.";

    [Reactive] private SculptMode _mode = SculptMode.Elevate;

    [Reactive] private double _offset = 0.1;
    [Reactive] private double _decay = 0;
    [Reactive] private double? _max = 1;
    [Reactive] private double? _min = -1;

    public SculptTool() : base(
        ToolKey,
        ToolKind.Raster,
        MaterialIconKind.SineWave,
        "Depress or elevate topo data"
    )
    {
        Brush.Hardness = 0.5;
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        base.OnKeyDown(key, modifiers, data);

        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            SwitchMode();
        }
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            SwitchMode();
        }
    }

    protected override SculptAction NewAction(VecRaw raw)
    {
        return new SculptAction("Sculpt")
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

        var diff = Offset * force;
        var currentDiff = Math.Abs(_action!.GetDiff(index));
        if (Math.Clamp(Decay, 0, 1) > 0 && diff > 0 && currentDiff > 0)
        {
            diff *= diff / currentDiff * (1 - Decay);
        }

        double value;
        if (Mode == SculptMode.Depress)
        {
            value = buffer[index] + (_isPrimary ? -diff : diff);
        }
        else
        {
            value = buffer[index] + (_isPrimary ? diff : -diff);
        }

        value = Math.Clamp(value, Min ?? double.MinValue, Max ?? double.MaxValue);
        if (buffer[index] == value)
        {
            return 0;
        }

        return value - buffer[index];
    }

    private void SwitchMode()
    {
        if (Mode == SculptMode.Depress)
        {
            Mode = SculptMode.Elevate;
        }
        else
        {
            Mode = SculptMode.Depress;
        }
    }
}