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
    private readonly Dictionary<Guid, ObservableCollection<ulong>> _selectedMarkMap = [];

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

        foreach (var layer in data.GetLayers())
        {
            RegisterLayer(id, layer);
        }

        _actionsMap.Add(id, new());
        _selectedMarkMap.Add(id, []);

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
        _selectedMarkMap.Remove(id);

        base.Remove(id);
    }

    public void DeselecAllMarks(Guid documentId)
    {
        _selectedMarkMap[documentId].Clear();
    }

    public void DeselectMark(Guid documentId, ulong markId)
    {
        _selectedMarkMap[documentId].Remove(markId);
    }

    public ActionService GetActions(Guid id)
    {
        return _actionsMap[id];
    }

    public ReadOnlyObservableCollection<Guid> GetLayers(Guid id)
    {
        return new(_layerMap[id]);
    }

    public ReadOnlyObservableCollection<ulong> GetSelectedMarks(Guid id)
    {
        return new(_selectedMarkMap[id]);
    }

    public void SelectMark(Guid documentId, ulong markId)
    {
        if (_selectedMarkMap[documentId].Contains(markId))
        {
            return;
        }

        _selectedMarkMap[documentId].Add(markId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public Guid TryAddLayer(Guid documentId, Layer layer)
    {
        var document = Get(documentId)!;
        document.TryAddLayer(layer);

        return RegisterLayer(documentId, layer);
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
            return RegisterLayer(documentId, layer);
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
            return RegisterLayer(documentId, layer);
        }

        return null;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveLayer(Guid documentId, Guid layerId)
    {
        var document = Get(documentId)!;
        document.TryRemoveLayer((ulong)LayerService.Current.GetId(layerId)!);

        _layerMap[documentId].Remove(layerId);

        LayerService.Current.Remove(layerId);
    }

    private Guid RegisterLayer(Guid documentId, Layer layer)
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

        return layerUId;
    }
}