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
            TryAddLayer(id, layer);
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

    /// <exception cref="Backend.Exception"></exception>
    public Guid TryAddLayer(Guid documentId, Layer layer)
    {
        var document = Get(documentId)!;
        document.TryAddLayer(layer);

        return TryRegisterLayer(documentId, layer);
    }

    /// <exception cref="Backend.Exception"></exception>
    public Guid? TryNewLayerRaster(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerRaster();
        if (id is ulong layerId)
        {
            var layer = document.TryGetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            return TryRegisterLayer(documentId, layer);
        }

        return null;
    }

    /// <exception cref="Backend.Exception"></exception>
    public Guid? TryNewLayerVector(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.TryNewLayerVector();
        if (id is ulong layerId)
        {
            var layer = document.TryGetLayer(layerId)!;
            layer.SetName($"Layer {layerId}");
            return TryRegisterLayer(documentId, layer);
        }

        return null;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveLayer(Guid documentId, Guid layerId)
    {
        var document = Get(documentId)!;
        document.TryRemoveLayer(_layerIdMap[layerId]);

        _layerMap[documentId].Remove(layerId);
        _layerIdMap.Remove(layerId);
    }

    /// <exception cref="Backend.Exception"></exception>
    private Guid TryRegisterLayer(Guid documentId, Layer layer)
    {
        var document = Get(documentId)!;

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
        _layerIdMap.Add(layerUId, layer.GetId());

        return layerUId;
    }
}