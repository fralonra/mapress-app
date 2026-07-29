using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public abstract class MarkModel(Mark data) : NotifyPropChanged
{
    public Mark Data { get; } = data;

    public ulong Id => Data.GetId();

    public Label? GetLabel()
    {
        return Data.GetLabel();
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
    public Point Position
    {
        get => Data.GetPointGeo();
        set
        {
            if (Position != value)
            {
                Data.SetPointGeo(value.X, value.Y);
                OnPropChanged();
            }
        }
    }
}