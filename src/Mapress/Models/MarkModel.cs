using System;
using System.Collections.ObjectModel;
using System.Linq;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public abstract class MarkModel : NotifyPropChanged
{
    public Mark Data { get; }
    public bool HasLabel
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }

    public ulong Id => Data.GetId();
    public ulong LayerId { get; }

    public MarkModel(ulong layerId, Mark data)
    {
        Data = data;
        LayerId = layerId;

        HasLabel = GetLabel() is not null;
    }

    public Label? GetLabel()
    {
        return Data.GetLabel();
    }

    public void NewLabel()
    {
        Data.NewLabel();

        HasLabel = true;
    }

    public void RemoveLabel()
    {
        Data.RemoveLabel();

        HasLabel = false;
    }

    public void SetLabel(Label label)
    {
        Data.AddLabel(label);

        HasLabel = true;
    }
}

public abstract class SymbolicMarkModel : MarkModel
{
    public ulong SymbolId
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public string SymbolSetId
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }

    public SymbolicMarkModel(ulong layerId, Mark data) : base(layerId, data)
    {
        if (!data.IsBlock() && !data.IsLine() && !data.IsPoint())
        {
            throw new ApplicationException($"Mark {data.GetId()} is not a symbolic mark");
        }

        SymbolId = (ulong)Data.GetSymbolId()!;
        SymbolSetId = Data.GetSymbolSetId()!;
    }

    /// <exception cref="Exception"></exception>
    public void TrySetSymbolRef(string symbolSetId, ulong symbolId)
    {
        Data.SetSymbolRef(symbolSetId, symbolId);
        SymbolId = symbolId;
        SymbolSetId = symbolSetId;
    }
}

public sealed class BlockMarkModel(ulong layerId, Mark data) : SymbolicMarkModel(layerId, data)
{
    public ObservableCollection<int> SelectedNodes = [];
    public int? HighlightNode;

    public Point[] Exterior
    {
        get => Data.GetBlockExterior();
        set
        {
            if (!Exterior.SequenceEqual(value))
            {
                Data.SetBlockExterior(value);
                OnPropChanged();
            }
        }
    }

    public (int, int)? GetIndexOfInterior(int index)
    {
        if (index < Exterior.Length)
        {
            return null;
        }

        int i = index - Exterior.Length;
        for (var m = 0; m < Interiors.Length; m++)
        {
            var interior = Interiors[m];
            i -= interior.Length;
            if (i < 0)
            {
                return (m, i + interior.Length);
            }
        }

        return null;
    }

    public Point[][] Interiors
    {
        get => Data.GetBlockInteriors();
    }

    /// <exception cref="Exception"></exception>
    public Point[] TryGetInterior(ulong index)
    {
        return Data.GetBlockInterior(index);
    }

    /// <exception cref="System.IndexOutOfRangeException"></exception>
    public Point? TryGetNode(int index)
    {
        var idx = GetIndexOfInterior(index);
        if (idx is not null)
        {
            return Interiors[idx.Value.Item1][idx.Value.Item2];
        }

        if (index < Exterior.Length)
        {
            return Exterior[index];
        }

        return null;
    }

    /// <exception cref="System.IndexOutOfRangeException"></exception>
    public void TrySetNode(int index, Point point)
    {
        var idx = GetIndexOfInterior(index);
        if (idx is not null)
        {
            var interior = Interiors[idx.Value.Item1];
            var pointIndex = idx.Value.Item2;
            if (pointIndex == 0)
            {
                // Manually close path
                interior[^1] = point;
            }
            interior[pointIndex] = point;

            Data.SetBlockInterior((ulong)idx.Value.Item1, interior);
            OnPropChanged(nameof(Interiors));
            return;
        }

        if (index < Exterior.Length)
        {
            var path = Exterior;
            if (index == 0)
            {
                // Manually close path
                path[^1] = point;
            }
            path[index] = point;
            Data.SetBlockExterior(path);
            OnPropChanged(nameof(Exterior));
        }
    }

    /// <exception cref="Exception"></exception>
    public void TryRemoveInterior(ulong index)
    {
        Data.RemoveBlockInterior(index);
        OnPropChanged(nameof(Interiors));
    }

    /// <exception cref="Exception"></exception>
    public void TrySetInterior(ulong index, Point[] interior)
    {
        Data.SetBlockInterior(index, interior);
        OnPropChanged(nameof(Interiors));
    }
}

public sealed class ExternalMarkModel(ulong layerId, Mark data) : MarkModel(layerId, data)
{
    public External External
    {
        get => Data.GetExternal()!;
        set
        {
            if (!External.Equals(value))
            {
                Data.SetExternal(value);
                OnPropChanged();
            }
        }
    }
}

public sealed class LabelMarkModel(ulong layerId, Mark data) : SymbolicMarkModel(layerId, data)
{
}

public sealed class LineMarkModel(ulong layerId, Mark data) : SymbolicMarkModel(layerId, data)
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

                if (GetLabel() is Label label)
                {
                    if (label.GetPosition() is LabelPosition.Follow position)
                    {
                        label.SetPosition(
                            new LabelPosition.Follow(new LabelFollowConfig(value, position.V1.Rotate))
                        );
                    }
                }

                OnPropChanged();
            }
        }
    }
}

public sealed class PointMarkModel(ulong layerId, Mark data) : SymbolicMarkModel(layerId, data)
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
