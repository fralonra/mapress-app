using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Mapress.Models;

namespace Mapress.Services;

public class DocumentService : StoreServiceBase<DocumentModel>
{
    private readonly Dictionary<Guid, ActionService> _actionsMap = [];
    private readonly Dictionary<Guid, ObservableCollection<Guid>> _layerMap = [];
    private readonly Dictionary<Guid, ulong> _layerIdMap = [];

    public static DocumentService Current { get; } = new();

    private DocumentService() { }

    public override void Remove(Guid id)
    {
        base.Remove(id);
        _actionsMap.Remove(id);
        _layerMap.Remove(id);
    }

    public ActionService GetActions(Guid id)
    {
        if (!_actionsMap.ContainsKey(id))
        {
            _actionsMap.Add(id, new());
        }
        return _actionsMap[id];
    }

    public ReadOnlyObservableCollection<Guid> GetLayers(Guid id)
    {
        if (!_layerMap.ContainsKey(id))
        {
            _layerMap.Add(id, []);
        }
        return new(_layerMap[id]);
    }

    public Guid? NewLayerRaster(Guid documentId)
    {
        var document = Get(documentId)!;

        var id = document.NewLayerRaster();
        if (id is ulong layerId)
        {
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

        _layerMap.GetValueOrDefault(documentId)!.Remove(layerId);
        _layerIdMap.Remove(layerId);
    }

    private Guid AddLayer(DocumentModel document, Guid documentId, ulong layerId)
    {
        var layer = document.GetLayer(layerId)!;
        layer.SetName($"Layer {layerId}");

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

        _layerMap.GetValueOrDefault(documentId)!.Add(layerUId);
        _layerIdMap.Add(layerUId, layerId);

        return layerUId;
    }
}