using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public class DocumentService : StoreServiceBase<DocumentModel>
{
    private readonly Dictionary<Guid, ActionService> _actionsMap = [];

    private readonly Dictionary<Guid, ObservableCollection<Guid>> _layerMap = [];
    private readonly Dictionary<Guid, ObservableCollection<MarkModel>> _layerMarkMap = [];

    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _markMap = [];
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
        _markMap.Add(id, []);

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
            _layerMarkMap.Remove(layerId);
            LayerService.Current.Remove(layerId);
        }
        _actionsMap.Remove(id);
        _layerMap.Remove(id);
        foreach (var markId in _markMap[id])
        {
            _markMap.Remove(id);
            LabelService.Current.Remove(id, markId.Key);
        }
        _selectedMarkMap.Remove(id);

        base.Remove(id);
    }

    public void DeselecAllMarks(Guid documentId)
    {
        _selectedMarkMap.GetValueOrDefault(documentId)?.Clear();
    }

    public void DeselectMark(Guid documentId, ulong markId)
    {
        _selectedMarkMap.GetValueOrDefault(documentId)?.Remove(markId);
    }

    public ActionService GetActions(Guid id)
    {
        return _actionsMap[id];
    }

    public ReadOnlyObservableCollection<MarkModel> GetLayerMarks(Guid layerId)
    {
        if (!_layerMarkMap.ContainsKey(layerId))
        {
            _layerMarkMap.Add(layerId, new([]));
        }
        return new(_layerMarkMap[layerId]);
    }

    public ReadOnlyObservableCollection<Guid> GetLayers(Guid id)
    {
        if (!_layerMap.ContainsKey(id))
        {
            _layerMap.Add(id, new([]));
        }
        return new(_layerMap[id]);
    }

    public MarkModel? GetMark(Guid documentId, ulong markId)
    {
        return _markMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public ReadOnlyObservableCollection<ulong> GetSelectedMarks(Guid id)
    {
        if (!_selectedMarkMap.ContainsKey(id))
        {
            _selectedMarkMap.Add(id, new([]));
        }
        return new(_selectedMarkMap[id]);
    }

    public void RegisterMark(Guid documentId, Guid layerId, Mark mark)
    {
        if (!_markMap.ContainsKey(documentId))
        {
            _markMap.Add(documentId, []);
        }
        var marks = _markMap[documentId];

        if (!_layerMarkMap.ContainsKey(layerId))
        {
            _layerMarkMap.Add(layerId, []);
        }
        var layerMarks = _layerMarkMap[layerId];

        MarkModel model;
        if (mark.IsBlock())
        {
            model = new BlockMarkModel(mark);
        }
        else if (mark.IsLabel())
        {
            model = new LabelMarkModel(mark);
        }
        else if (mark.IsLine())
        {
            model = new LineMarkModel(mark);
        }
        else if (mark.IsPoint())
        {
            model = new PointMarkModel(mark);
        }
        else
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        marks.Add(mark.GetId(), model);
        layerMarks.Add(model);
    }

    public void SelectMark(Guid documentId, ulong markId)
    {
        _selectedMarkMap.GetValueOrDefault(documentId)?.Add(markId);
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

        _layerMap.GetValueOrDefault(documentId)?.Remove(layerId);

        var layerMarks = _layerMarkMap.GetValueOrDefault(layerId);
        if (layerMarks is not null)
        {
            var marks = _markMap.GetValueOrDefault(documentId);
            if (marks is not null)
            {
                foreach (var mark in layerMarks)
                {
                    marks.Remove(mark.Id);
                    DeselectMark(documentId, mark.Id);
                }
            }
        }
        _layerMarkMap.Remove(layerId);

        LayerService.Current.Remove(layerId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveMark(Guid documentId, Guid layerId, ulong markId)
    {
        Get(documentId)?.TryRemoveMark(markId);

        var layerMarks = _layerMarkMap.GetValueOrDefault(layerId);
        if (layerMarks is not null)
        {
            var mark = layerMarks.FirstOrDefault(x => x.Id == markId)!;
            layerMarks.Remove(mark);
        }

        _markMap.GetValueOrDefault(documentId)?.Remove(markId);

        LabelService.Current.Remove(documentId, markId);

        DeselectMark(documentId, markId);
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
            var model = new VectorLayerModel(layer);

            layerUId = LayerService.Current.Register(model);

            _layerMarkMap.Add(layerUId, new([]));
            foreach (var mark in model.TryGetMarks())
            {
                RegisterMark(documentId, layerUId, mark);
            }
        }

        if (!_layerMap.ContainsKey(documentId))
        {
            _layerMap.Add(documentId, []);
        }
        _layerMap[documentId].Add(layerUId);

        return layerUId;
    }
}