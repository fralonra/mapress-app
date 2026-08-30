using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Services;

namespace Mapress.Models;

public sealed class DocumentModel(Document data) : NotifyPropChanged
{
    public Document Data { get; } = data;

    public ActionService Action { get; } = new();
    public ObservableCollection<ulong> Layers = [];
    public ObservableCollection<ulong> SelectedMarks = [];

    public ulong? Layer
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public string Name
    {
        get => Data.GetName();
        set
        {
            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }
    public ushort Width
    {
        get => Data.GetWidth();
        set
        {
            if (Width != value)
            {
                Data.SetWidth(value);
                OnPropChanged();
            }
        }
    }
    public ushort Height
    {
        get => Data.GetHeight();
        set
        {
            if (Height != value)
            {
                Data.SetHeight(value);
                OnPropChanged();
            }
        }
    }

    public Layer[] GetLayers()
    {
        return Data.GetLayers();
    }

    /// <exception cref="Exception"></exception>
    public void TryAddLayer(ulong index, Layer layer)
    {
        Data.AddLayer(index, layer);
    }

    /// <exception cref="Exception"></exception>
    public void TryAddMark(ulong layerId, ulong index, Mark mark)
    {
        Data.AddMark(layerId, index, mark);
    }

    /// <exception cref="Exception"></exception>
    public Layer? TryGetLayer(ulong id)
    {
        return Data.GetLayer(id);
    }

    /// <exception cref="Exception"></exception>
    public Mark? TryGetMark(ulong id)
    {
        return Data.GetMark(id);
    }

    /// <exception cref="Exception"></exception>
    public void TryMoveLayer(ulong from, ulong to)
    {
        Data.MoveLayer(from, to);
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLayerRaster()
    {
        return Data.NewLayerRaster();
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLayerVector()
    {
        return Data.NewLayerVector();
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewBlock(ulong layerId, Point[] exterior)
    {
        var id = Data.NewBlock(layerId);
        if (id is ulong markId)
        {
            var mark = Data.GetMark(markId);
            if (mark is null)
            {
                Serilog.Log.Error($"Cannot access mark {markId}");
                return null;
            }

            mark.SetBlockExterior(exterior);
        }

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLabel(ulong layerId, string text, Color fill, LabelPosition position)
    {
        var id = Data.NewLabel(layerId);
        if (id is ulong markId)
        {
            var mark = Data.GetMark(markId);
            if (mark is null)
            {
                Serilog.Log.Error($"Cannot access mark {markId}");
                return null;
            }

            var label = mark.GetLabel()!;
            label.SetText(text);
            label.SetFill(fill);
            label.SetPosition(position);
        }

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLine(ulong layerId, Point[] path)
    {
        var id = Data.NewLine(layerId);
        if (id is ulong markId)
        {
            var mark = Data.GetMark(markId);
            if (mark is null)
            {
                Serilog.Log.Error($"Cannot access mark {markId}");
                return null;
            }

            mark.SetLineGeo(path);
        }

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewPoint(ulong layerId, Avalonia.Point position)
    {
        var id = Data.NewPoint(layerId);
        if (id is ulong markId)
        {
            var mark = Data.GetMark(markId);
            if (mark is null)
            {
                Serilog.Log.Error($"Cannot access mark {markId}");
                return null;
            }

            mark.SetPointGeo(position.X, position.Y);
        }

        return id;
    }

    /// <exception cref="Exception"></exception>
    public void TryRemoveLayer(ulong id)
    {
        Data.RemoveLayer(id);
    }

    /// <exception cref="Exception"></exception>
    public void TryRemoveMark(ulong id)
    {
        Data.RemoveMark(id);
    }
}