using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public class DocumentService : StoreServiceBase<DocumentModel>
{
    private readonly Dictionary<Guid, ActionService> _actionsMap = [];
    private readonly Dictionary<Guid, ObservableCollection<Guid>> _layerMap = [];
    private readonly Dictionary<Guid, ulong> _layerIdMap = [];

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

        _layerMap.Add(id, new([]));

        ulong layerIndex = 0;
        foreach (var layer in data.GetLayers())
        {
            AddLayer(data, id, layerIndex);
            layerIndex++;
        }

        _actionsMap.Add(id, new());

        return id;
    }

    public override void Remove(Guid id)
    {
        foreach (var layerId in _layerMap[id])
        {
            LayerService.Current.Remove(layerId);
        }
        _actionsMap.Remove(id);
        _layerMap.Remove(id);
        _layerIdMap.Remove(id);

        base.Remove(id);
    }

    public ActionService GetActions(Guid id)
    {
        return _actionsMap[id];
    }

    public ReadOnlyObservableCollection<Guid> GetLayers(Guid id)
    {
        return new(_layerMap[id]);
    }

    public Guid? NewLayerRaster(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.NewLayerRaster();
        if (id is ulong layerId)
        {
            var layer = document.GetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            return AddLayer(document, documentId, layerId);
        }

        return null;
    }

    public Guid? NewLayerVector(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.NewLayerVector();
        if (id is ulong layerId)
        {
            var layer = document.GetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            return AddLayer(document, documentId, layerId);
        }

        return null;
    }

    public void RemoveLayer(Guid documentId, Guid layerId)
    {
        var document = Get(documentId)!;

        if (!document.RemoveLayer(_layerIdMap[layerId]))
        {
            return;
        }

        _layerMap[documentId].Remove(layerId);
        _layerIdMap.Remove(layerId);
    }

    private Guid AddLayer(DocumentModel document, Guid documentId, ulong layerId)
    {
        var layer = document.GetLayer(layerId)!;

        Guid layerUId;
        if (layer.IsRaster())
        {
            layerUId = LayerService.Current.Register(new RasterLayerModel(document.Width, document.Height, layer));
        }
        else
        {
            layerUId = LayerService.Current.Register(new VectorLayerModel(layer));
        }

        if (!_layerMap.ContainsKey(documentId))
        {
            _layerMap.Add(documentId, []);
        }

        _layerMap[documentId].Add(layerUId);
        _layerIdMap.Add(layerUId, layerId);

        return layerUId;
    }
}