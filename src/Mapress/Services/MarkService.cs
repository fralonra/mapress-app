using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class MarkService
{
    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _documentMarkMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, ObservableCollection<MarkModel>>> _layerMarkMap = [];

    public static MarkService Current { get; } = new();

    private MarkService() { }

    public MarkModel? Get(Guid documentId, ulong markId)
    {
        return _documentMarkMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public ReadOnlyObservableCollection<MarkModel> GetMarks(Guid documentId, ulong layerId)
    {
        if (!_layerMarkMap.ContainsKey(documentId))
        {
            _layerMarkMap.Add(documentId, []);
        }
        if (!_layerMarkMap[documentId].ContainsKey(layerId))
        {
            _layerMarkMap[documentId].Add(layerId, []);
        }
        return new(_layerMarkMap[documentId][layerId]);
    }

    public void Register(Guid documentId, ulong layerId, Mark mark)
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

        if (!_layerMarkMap.ContainsKey(documentId))
        {
            _layerMarkMap.Add(documentId, []);
        }
        if (!_layerMarkMap[documentId].ContainsKey(layerId))
        {
            _layerMarkMap[documentId].Add(layerId, []);
        }
        _layerMarkMap[documentId][layerId].Add(model);

        if (!_documentMarkMap.ContainsKey(documentId))
        {
            _documentMarkMap.Add(documentId, []);
        }
        _documentMarkMap[documentId].Add(model.Id, model);
    }

    public void Remove(Guid documentId, ulong layerId, ulong markId)
    {
        var marks = _layerMarkMap[documentId][layerId];
        var mark = marks.FirstOrDefault(x => x.Id == markId);
        marks.Remove(mark!);

        _documentMarkMap[documentId].Remove(markId);

        LabelService.Current.Remove(documentId, markId);
    }

    public void RemoveFromLayer(Guid documentId, ulong layerId)
    {
        if (!_layerMarkMap.GetValueOrDefault(documentId)?.ContainsKey(layerId) ?? false)
        {
            return;
        }

        foreach (var mark in _layerMarkMap[documentId][layerId])
        {
            _documentMarkMap[documentId].Remove(mark.Id);
        }

        _layerMarkMap[documentId].Remove(layerId);
    }
}