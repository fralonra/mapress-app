using System.Collections.ObjectModel;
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

    public ulong? GetSymbolId()
    {
        return Data.GetSymbolId();
    }

    public string? GetSymbolSetId()
    {
        return Data.GetSymbolSetId();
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
    public ObservableCollection<int> SelectedNodes = [];
    public int? HighlightNode;
}

public sealed class LabelMarkModel(Mark data) : MarkModel(data)
{
}

public sealed class LineMarkModel(Mark data) : MarkModel(data)
{
    public ObservableCollection<int> SelectedNodes = [];
    public int? HighlightNode;

    public Point[] Path
    {
        get => Data.GetLineGeo();
        set
        {
            if (Path != value)
            {
                Data.SetLineGeo(value);
                OnPropChanged();
            }
        }
    }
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