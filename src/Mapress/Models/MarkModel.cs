using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public abstract class MarkModel : NotifyPropChanged
{
    public Mark Data { get; }

    public ulong Id => Data.GetId();

    public MarkModel(Mark data)
    {
        Data = data;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TrySetPointGeo(Avalonia.Point point)
    {
        Data.SetPointGeo(new(point.X, point.Y));
    }

    public bool IsBlock()
    {
        return Data.IsBlock();
    }

    public bool IsLabel()
    {
        return Data.IsLabel();
    }

    public bool IsLine()
    {
        return Data.IsLine();
    }

    public bool IsPoint()
    {
        return Data.IsPoint();
    }
}

public sealed class BlockMarkModel(Mark data) : MarkModel(data)
{
}

public sealed class LabelMarkModel(Mark data) : MarkModel(data)
{
}

public sealed class LineMarkModel(Mark data) : MarkModel(data)
{
}

public sealed class PointMarkModel(Mark data) : MarkModel(data)
{
}