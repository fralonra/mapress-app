using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService
{
    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _documentMarkMap = [];
    // private readonly Dictionary<Guid, ObservableCollection<ulong>> _layerIdMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, LayerModel>> _layerMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, ObservableCollection<MarkModel>>> _layerMarkMap = [];

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public LayerModel? Get(Guid documentId, ulong id)
    {
        return _layerMap.GetValueOrDefault(documentId)?.GetValueOrDefault(id);
    }

    // public ReadOnlyObservableCollection<ulong> GetLayers(Guid documentId)
    // {
    //     if (!_layerIdMap.ContainsKey(documentId))
    //     {
    //         _layerIdMap.Add(documentId, []);
    //     }
    //     return new(_layerIdMap[documentId]);
    // }

    public MarkModel? GetMark(Guid documentId, ulong markId)
    {
        return _documentMarkMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public ReadOnlyObservableCollection<MarkModel> GetMarks(Guid documentId, ulong id)
    {
        return new(_layerMarkMap[documentId][id]);
    }

    public ulong Register(Guid documentId, LayerModel data)
    {
        // if (!_layerIdMap.ContainsKey(documentId))
        // {
        //     _layerIdMap.Add(documentId, []);
        // }
        // _layerIdMap[documentId].Add(data.Id);

        if (!_layerMap.ContainsKey(documentId))
        {
            _layerMap.Add(documentId, []);
        }
        _layerMap[documentId].Add(data.Id, data);

        if (data is VectorLayerModel model)
        {
            if (!_layerMarkMap.ContainsKey(documentId))
            {
                _layerMarkMap.Add(documentId, []);
            }
            _layerMarkMap[documentId].Add(data.Id, []);

            foreach (var mark in model.TryGetMarks())
            {
                RegisterMark(documentId, data.Id, mark);
            }
        }

        return data.Id;
    }

    public void RegisterMark(Guid documentId, ulong id, Mark mark)
    {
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

        _layerMarkMap[documentId][id].Add(model);

        if (!_documentMarkMap.ContainsKey(documentId))
        {
            _documentMarkMap.Add(documentId, []);
        }
        _documentMarkMap[documentId].Add(model.Id, model);
    }

    public void Remove(Guid documentId, ulong id)
    {
        // _layerIdMap[documentId].Remove(id);
        _layerMap[documentId].Remove(id);

        if (_documentMarkMap.ContainsKey(documentId))
        {
            foreach (var mark in _layerMarkMap[documentId][id])
            {
                _documentMarkMap[documentId].Remove(mark.Id);
            }
        }
        _layerMarkMap[documentId].Remove(id);
    }

    public void RemoveMark(Guid documentId, ulong id, ulong markId)
    {
        var marks = _layerMarkMap[documentId][id];
        var mark = marks.FirstOrDefault(x => x.Id == markId);
        marks.Remove(mark!);

        _documentMarkMap[documentId].Remove(markId);
    }
}