using System.Collections.Generic;
using System.Linq;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Actions;

public abstract class BrushActionBase(string label) : ActionBase(label)
{
    private bool _isProcessing = true;

    private readonly Dictionary<int, double> _finalDiffs = [];
    private readonly Dictionary<int, double> _processedDiffs = [];

    public required VecRaw Raw;

    public override void Execute()
    {
        var buffer = Utils.GenerateSpan<double>(Raw);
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

        var buffer = Utils.GenerateSpan<double>(Raw);
        foreach (var (index, diff) in _finalDiffs)
        {
            buffer[index] -= diff;
        }
    }

    public double GetDiff(int index)
    {
        return _finalDiffs.GetValueOrDefault(index);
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