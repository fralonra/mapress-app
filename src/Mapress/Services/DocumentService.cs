using System;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public class DocumentService : StoreServiceBase<DocumentModel>
{
    public static DocumentService Current { get; } = new();

    private DocumentService() { }

    public override void Clear()
    {
        foreach (var id in _store.Keys)
        {
            Remove(id);
        }
        base.Clear();
    }

    public override Guid Register(DocumentModel data)
    {
        var id = base.Register(data);

        foreach (var layer in data.GetLayers())
        {
            RegisterLayer(id, layer);
        }

        return id;
    }

    public override void Remove(Guid id)
    {
        foreach (var layerId in Get(id)!.Layers.ToArray())
        {
            LayerService.Current.Remove(id, layerId);
        }

        base.Remove(id);
    }

    public void DeselectAllMarks(Guid id)
    {
        Get(id)!.SelectedMarks.Clear();
    }

    public void DeselectMark(Guid documentId, ulong markId)
    {
        Get(documentId)!.SelectedMarks.Remove(markId);
    }

    public ulong? GetLayerIndexOfMark(Guid documentId, ulong markId)
    {
        return Get(documentId)!.GetMarkLayer(markId);
    }

    public void SelectMark(Guid documentId, ulong markId)
    {
        var document = Get(documentId)!;
        document.SelectedMarks.Add(markId);

        var layerId = MarkService.Current.Get(documentId, markId)!.LayerId;
        document.Layer = layerId;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryAddLayer(Guid documentId, ulong index, Layer layer)
    {
        var document = Get(documentId)!;
        document.TryAddLayer(index, layer);

        RegisterLayerAtIndex(documentId, (int)index, layer);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryAddMark(Guid documentId, ulong layerId, ulong index, Mark mark)
    {
        var document = Get(documentId)!;
        document.TryAddMark(layerId, index, mark);

        LayerService.Current.RegisterMarkAtIndex(documentId, layerId, (int)index, mark);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryMoveLayer(Guid documentId, int from, int to)
    {
        var document = Get(documentId)!;
        document.TryMoveLayer((ulong)from, (ulong)to);

        Get(documentId)!.Layers.Move(from, to);
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewLayerRaster(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerRaster();

        var layer = document.TryGetLayer(id);
        layer.SetName($"Layer {id}");
        RegisterLayer(documentId, layer);
        return id;
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewLayerVector(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerVector();

        var layer = document.TryGetLayer(id);
        layer.SetName($"Layer {id}");
        RegisterLayer(documentId, layer);
        return id;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveLayer(Guid documentId, ulong layerId)
    {
        var model = Get(documentId)!;
        model.TryRemoveLayer(layerId);
        model.Layers.Remove(layerId);

        LayerService.Current.Remove(documentId, layerId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryRemoveMark(Guid documentId, ulong layerId, ulong markId)
    {
        var index = Get(documentId)!.TryRemoveMark(markId);

        LayerService.Current.RemoveMark(documentId, layerId, markId);

        DeselectMark(documentId, markId);

        return index;
    }

    private void RegisterLayer(Guid id, Layer layer)
    {
        LayerService.Current.Register(id, layer);

        Get(id)!.Layers.Add(layer.GetId());
    }

    private void RegisterLayerAtIndex(Guid id, int index, Layer layer)
    {
        LayerService.Current.Register(id, layer);

        Get(id)!.Layers.Insert(index, layer.GetId());
    }
}