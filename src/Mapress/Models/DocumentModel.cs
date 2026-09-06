using System;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Models;

public sealed class DocumentModel(Guid projectId, Document data) : NotifyPropChanged
{
    public Document Data { get; } = data;
    public Guid ProjectId { get; } = projectId;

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
    }
    public ushort Height
    {
        get => Data.GetHeight();
    }
    public (ushort, ushort) Size
    {
        get => (Width, Height);
    }

    public Layer[] GetLayers()
    {
        return Data.GetLayers();
    }

    public void Resize(ResizeParameters parameters)
    {
        Data.Resize(
            parameters.Width,
            parameters.Height,
            parameters.OffsetX,
            parameters.OffsetY
        );
        OnPropChanged(nameof(Size));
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
    public Layer TryGetLayer(ulong id)
    {
        return Data.GetLayer(id);
    }

    /// <exception cref="Exception"></exception>
    public Mark TryGetMark(ulong id)
    {
        return Data.GetMark(id);
    }

    /// <exception cref="Exception"></exception>
    public void TryMoveLayer(ulong from, ulong to)
    {
        Data.MoveLayer(from, to);
    }

    /// <exception cref="Exception"></exception>
    public ulong TryNewLayerRaster()
    {
        return Data.NewLayerRaster();
    }

    /// <exception cref="Exception"></exception>
    public ulong TryNewLayerVector()
    {
        return Data.NewLayerVector();
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewBlock(ulong layerId, Point[] exterior)
    {
        var id = Data.NewBlock(layerId);

        var mark = Data.GetMark(id);
        if (mark is null)
        {
            Serilog.Log.Error($"Cannot access mark {id}");
            return null;
        }

        mark.SetBlockExterior(exterior);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewExternal(ulong layerId, External external)
    {
        var id = Data.NewExternal(layerId, external);

        var mark = Data.GetMark(id);
        if (mark is null)
        {
            Serilog.Log.Error($"Cannot access mark {id}");
            return null;
        }

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLabel(ulong layerId, string text, Color fill, LabelPosition position)
    {
        var id = Data.NewLabel(layerId);

        var mark = Data.GetMark(id);
        if (mark is null)
        {
            Serilog.Log.Error($"Cannot access mark {id}");
            return null;
        }

        var label = mark.GetLabel()!;
        label.SetText(text);
        label.SetFill(fill);
        label.SetPosition(position);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewLine(ulong layerId, Point[] path)
    {
        var id = Data.NewLine(layerId);

        var mark = Data.GetMark(id);
        if (mark is null)
        {
            Serilog.Log.Error($"Cannot access mark {id}");
            return null;
        }

        mark.SetLineGeo(path);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong? TryNewPoint(ulong layerId, Avalonia.Point position)
    {
        var id = Data.NewPoint(layerId);

        var mark = Data.GetMark(id);
        if (mark is null)
        {
            Serilog.Log.Error($"Cannot access mark {id}");
            return null;
        }

        mark.SetPointGeo(position.X, position.Y);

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