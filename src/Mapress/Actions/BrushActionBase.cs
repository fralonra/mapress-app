using System.Collections.Generic;
using System.Linq;
using Mapress.Common;
using Mapress.Tools;

namespace Mapress.Actions;

public abstract class BrushActionBase(
    string label,
    ToolData data
) : ActionBase(
    label,
    data
)
{
    private bool _isProcessing = true;

    protected Dictionary<int, double> _finalDiffs = [];
    protected Dictionary<int, double> _processedDiffs = [];

    public override void Execute()
    {
        var raw = Data.Raster?.TryRasterRaw();
        if (raw is null)
        {
            return;
        }

        var buffer = Utils.GenerateSpan(raw);
        if (_isProcessing)
        {
            foreach (var index in _processedDiffs.Keys.ToArray())
            {
                if (_processedDiffs.Remove(index, out double diff))
                {
                    buffer[index] += diff;
                    if (_finalDiffs.ContainsKey(index))
                    {
                        _finalDiffs[index] += diff;
                    }
                    else
                    {
                        _finalDiffs[index] = diff;
                    }
                }
            }
        }
        else
        {
            foreach (var (index, diff) in _finalDiffs)
            {
                buffer[index] += diff;
            }
        }
    }

    public override void Undo()
    {
        _isProcessing = false;

        var raw = Data.Raster?.TryRasterRaw();
        if (raw is null)
        {
            return;
        }

        var buffer = Utils.GenerateSpan(raw);
        foreach (var (index, diff) in _finalDiffs)
        {
            buffer[index] -= diff;
        }
    }

    public void SetDiff(int index, double diff)
    {
        if (!_isProcessing)
        {
            return;
        }

        _processedDiffs[index] = diff;
    }
}