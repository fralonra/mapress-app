using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public class DocumentService : StoreServiceBase<DocumentModel>
{
    // private readonly Dictionary<Guid, ActionService> _actionsMap = [];
    // private readonly Dictionary<Guid, ObservableCollection<ulong>> _layerMap = [];
    // private readonly Dictionary<Guid, ObservableCollection<ulong>> _selectedMarkMap = [];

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

        // _layerMap.Add(id, new([]));
        foreach (var layer in data.GetLayers())
        {
            RegisterLayer(id, layer);
        }

        // _actionsMap.Add(id, new());
        // _selectedMarkMap.Add(id, []);

        return id;
    }

    public override void Remove(Guid id)
    {
        foreach (var layerId in Get(id)!.Layers.ToArray())
        {
            LayerService.Current.Remove(id, layerId);
        }
        // _layerMap.Remove(id);

        // _actionsMap.Remove(id);
        // _selectedMarkMap.Remove(id);

        base.Remove(id);
    }

    public void DeselecAllMarks(Guid id)
    {
        Get(id)!.SelectedMarks.Clear();
    }

    public void DeselectMark(Guid documentId, ulong markId)
    {
        Get(documentId)!.SelectedMarks.Remove(markId);
    }

    // public ActionService GetActions(Guid id)
    // {
    //     return Get(id)!.Action;
    // }

    // public ReadOnlyObservableCollection<ulong> GetLayers(Guid id)
    // {
    //     return new(_layerMap[id]);
    // }

    // public ReadOnlyObservableCollection<ulong> GetSelectedMarks(Guid id)
    // {
    //     if (!_selectedMarkMap.ContainsKey(id))
    //     {
    //         _selectedMarkMap.Add(id, new([]));
    //     }
    //     return new(_selectedMarkMap[id]);
    // }

    public void SelectMark(Guid documentId, ulong markId)
    {
        Get(documentId)!.SelectedMarks.Add(markId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryAddLayer(Guid documentId, ulong index, Layer layer)
    {
        var document = Get(documentId)!;
        document.TryAddLayer(index, layer);

        RegisterLayerAtIndex(documentId, (int)index, layer);

        // if ((ulong)_layerMap[documentId].Count - 1 != index)
        // {
        //     _layerMap[documentId].Move(_layerMap[documentId].Count - 1, (int)index);
        // }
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
    public ulong? TryNewLayerRaster(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerRaster();
        if (id is ulong layerId)
        {
            var layer = document.TryGetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            RegisterLayer(documentId, layer);
            return id;
        }

        return null;
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong? TryNewLayerVector(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerVector();
        if (id is ulong layerId)
        {
            var layer = document.TryGetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            RegisterLayer(documentId, layer);
            return id;
        }

        return null;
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
    public void TryRemoveMark(Guid documentId, ulong layerId, ulong markId)
    {
        Get(documentId)!.TryRemoveMark(markId);

        LayerService.Current.RemoveMark(documentId, layerId, markId);

        DeselectMark(documentId, markId);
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