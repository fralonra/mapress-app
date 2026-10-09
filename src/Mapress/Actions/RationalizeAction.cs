using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Common;
using Mapress.ViewModels;

namespace Mapress.Actions;

public sealed class RationalizeAction(string label) : ActionBase(label)
{
    private double[]? _originalBuffer;

    public required RationalizeParameter[] Parameters;
    public required VecRaw Raw;

    public override void Execute()
    {
        var buffer = Utils.GenerateSpan<double>(Raw);
        _originalBuffer = buffer.ToArray();

        for (var i = 0; i < buffer.Length; i++)
        {
            buffer[i] = Rationalize(buffer[i]);
        }
    }

    public override void Undo()
    {
        if (_originalBuffer is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(RationalizeAction)}: originalBuffer is null");
        }

        _originalBuffer.CopyTo(Utils.GenerateSpan<double>(Raw));
    }

    private double Rationalize(double value)
    {
        foreach (var param in Parameters)
        {
            var minOk = param.Min is null || value >= param.Min.Value;
            var maxOk = param.Max is null || value < param.Max.Value;
            if (minOk && maxOk)
            {
                return param.Value;
            }
        }

        throw new ApplicationException($"Failed to rationalize value: {value}");
    }
}