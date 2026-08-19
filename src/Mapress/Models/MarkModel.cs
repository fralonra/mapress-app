using System.Collections.ObjectModel;
using System.Linq;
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
}

public sealed class BlockMarkModel(Mark data) : MarkModel(data)
{
    public ObservableCollection<int> SelectedNodes = [];
    public int? HighlightNode;

    public Point[] Exterior
    {
        get => Data.GetBlockExterior();
        set
        {
            if (Exterior != value)
            {
                Data.SetBlockExterior(value);
                OnPropChanged();
            }
        }
    }

    public Point[][] Interiors
    {
        get => Data.GetBlockInteriors();
    }

    /// <exception cref="Backend.Exception"></exception>
    public Point[] TryGetInterior(ulong index)
    {
        return Data.GetBlockInterior(index);
    }

    /// <exception cref="System.IndexOutOfRangeException"></exception>
    public Point? TryGetNode(int index)
    {
        if (index < Exterior.Length)
        {
            return Exterior[index];
        }

        int i = index - Exterior.Length;
        for (var m = 0; m < Interiors.Length; m++)
        {
            var interior = Interiors[m];
            i -= interior.Length;
            if (i >= 0)
            {
                continue;
            }

            return interior[i + interior.Length];
        }

        return null;
    }

    /// <exception cref="System.IndexOutOfRangeException"></exception>
    public void TrySetNode(int index, Point point)
    {
        if (index < Exterior.Length)
        {
            var path = Exterior;
            path[index] = point;
            Data.SetBlockExterior(path);
            return;
        }

        int i = index - Exterior.Length;
        for (var m = 0; m < Interiors.Length; m++)
        {
            var interior = Interiors[m];
            i -= interior.Length;
            if (i >= 0)
            {
                continue;
            }

            if (i + interior.Length == 0)
            {
                // Manually close path
                interior[^1] = point;
            }
            interior[i + interior.Length] = point;

            Data.SetBlockInterior((ulong)m, interior);
            return;
        }
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveInterior(ulong index)
    {
        Data.RemoveBlockInterior(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TrySetInterior(ulong index, Point[] interior)
    {
        Data.SetBlockInterior(index, interior);
    }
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
            if (!Path.SequenceEqual(value))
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
            if (Position.X != value.X || Position.Y != value.Y)
            {
                Data.SetPointGeo(value.X, value.Y);
                OnPropChanged();
            }
        }
    }
}