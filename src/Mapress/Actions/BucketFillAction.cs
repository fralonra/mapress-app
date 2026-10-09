using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Actions;

public sealed class BucketFillAction(string label) : ActionBase(label)
{
    private readonly Dictionary<int, double> _diffs = [];

    public required VecRaw Raw;

    public override void Execute()
    {
        var buffer = Utils.GenerateSpan<double>(Raw);
        foreach (var (index, diff) in _diffs)
        {
            buffer[index] += diff;
        }
    }

    public override void Undo()
    {
        var buffer = Utils.GenerateSpan<double>(Raw);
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