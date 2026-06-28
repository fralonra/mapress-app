using System.Collections.Generic;
using Mapress.Common;
using Mapress.Tools;

namespace Mapress.Actions;

public sealed class BucketFillAction(
    string label,
    ToolData data
) : ActionBase(
    label,
    data
)
{
    private readonly Dictionary<int, double> _diffs = [];

    public override void Execute()
    {
        var raw = Data.Raster?.TryRasterRaw();
        if (raw is null)
        {
            return;
        }

        var buffer = Utils.GenerateSpan(raw);
        foreach (var (index, diff) in _diffs)
        {
            buffer[index] += diff;
        }
    }

    public override void Undo()
    {
        var raw = Data.Raster?.TryRasterRaw();
        if (raw is null)
        {
            return;
        }

        var buffer = Utils.GenerateSpan(raw);
        foreach (var (index, diff) in _diffs)
        {
            buffer[index] -= diff;
        }
    }

    public void SetDiff(int index, double diff)
    {
        _diffs[index] = diff;
    }
}