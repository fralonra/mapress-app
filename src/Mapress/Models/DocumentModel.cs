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
    public readonly ObservableCollection<ulong> Layers = [];
    public readonly ObservableCollection<ulong> SelectedMarks = [];

    // TODO: to avoid ListBox lost selection when item moved
    // https://github.com/AvaloniaUI/Avalonia/issues/17819
    public ulong? MarkToBeSelected;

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

    public ulong? GetMarkLayer(ulong markId)
    {
        return Data.GetMarkLayer(markId);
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
    public Mark TryCloneMark(ulong layerId, Mark mark)
    {
        var markId = Data.GetNextMarkId();
        return TryCloneMark(layerId, markId, mark);
    }

    /// <exception cref="Exception"></exception>
    public Mark TryCloneMark(ulong layerId, ulong markId, Mark mark)
    {
        var newMark = BackendMethods.CloneMark(markId, mark);
        Data.AddMark(layerId, null, newMark);

        return newMark;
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
    public ulong TryNewBlock(ulong layerId, Point[] exterior)
    {
        var id = Data.NewBlock(layerId);

        var mark = Data.GetMark(id);
        mark.SetBlockExterior(exterior);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong TryNewExternal(ulong layerId, External external)
    {
        return Data.NewExternal(layerId, external);
    }

    /// <exception cref="Exception"></exception>
    public ulong TryNewLabel(ulong layerId, string text, Color fill, LabelPosition position)
    {
        var id = Data.NewLabel(layerId);

        var mark = Data.GetMark(id);
        var label = mark.GetLabel()!;
        label.SetText(text);
        label.SetFill(fill);
        label.SetPosition(position);

        return id;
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
    public ulong TryNewLine(ulong layerId, Point[] path)
    {
        var id = Data.NewLine(layerId);

        var mark = Data.GetMark(id);
        mark.SetLineGeo(path);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public ulong TryNewPoint(ulong layerId, Avalonia.Point position)
    {
        var id = Data.NewPoint(layerId);

        var mark = Data.GetMark(id);
        mark.SetPointGeo(position.X, position.Y);

        return id;
    }

    /// <exception cref="Exception"></exception>
    public void TryRemoveLayer(ulong id)
    {
        Data.RemoveLayer(id);
    }

    /// <exception cref="Exception"></exception>
    public ulong TryRemoveMark(ulong id)
    {
        return Data.RemoveMark(id);
    }
}