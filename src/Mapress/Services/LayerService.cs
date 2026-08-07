using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService
{
    private readonly Dictionary<Guid, Dictionary<ulong, LayerModel>> _layerMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, ObservableCollection<ulong>>> _markMap = [];

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public LayerModel? Get(Guid documentId, ulong layerId)
    {
        return _layerMap.GetValueOrDefault(documentId)?.GetValueOrDefault(layerId);
    }

    public int GetMarkIndex(Guid documentId, ulong layerId, ulong markId)
    {
        return _markMap[documentId][layerId].IndexOf(markId);
    }

    public ReadOnlyObservableCollection<ulong> GetMarks(Guid documentId, ulong layerId)
    {
        return new(_markMap[documentId][layerId]);
    }

    public ulong Register(Guid documentId, Layer data)
    {
        LayerModel model;
        if (data.IsRaster())
        {
            var document = DocumentService.Current.Get(documentId)!;
            model = new RasterLayerModel(document.Width, document.Height, data);
        }
        else
        {
            model = new VectorLayerModel(data);
        }

        if (!_layerMap.ContainsKey(documentId))
        {
            _layerMap.Add(documentId, []);
        }
        _layerMap[documentId].Add(model.Id, model);

        if (model is VectorLayerModel vm)
        {
            if (!_markMap.ContainsKey(documentId))
            {
                _markMap.Add(documentId, new([]));
            }
            if (!_markMap[documentId].ContainsKey(model.Id))
            {
                _markMap[documentId].Add(model.Id, new([]));
            }

            foreach (var mark in vm.TryGetMarks())
            {
                RegisterMark(documentId, model.Id, mark);
            }
        }

        return model.Id;
    }

    public void RegisterMark(Guid documentId, ulong layerId, Mark mark)
    {
        MarkService.Current.Register(documentId, mark);

        _markMap[documentId][layerId].Add(mark.GetId());
    }

    public void RegisterMarkAtIndex(Guid documentId, ulong layerId, ulong index, Mark mark)
    {
        RegisterMark(documentId, layerId, mark);

        if ((ulong)_markMap[documentId][layerId].Count - 1 != index)
        {
            _markMap[documentId][layerId].Move(_markMap[documentId][layerId].Count - 1, (int)index);
        }
    }

    public void Remove(Guid documentId, ulong layerId)
    {
        _layerMap[documentId].Remove(layerId);

        if (!_markMap.GetValueOrDefault(documentId)?.ContainsKey(layerId) ?? false)
        {
            return;
        }

        var marks = _markMap[documentId][layerId];
        foreach (var markId in marks)
        {
            RemoveMark(documentId, layerId, markId);
        }

        _markMap[documentId].Remove(layerId);
    }

    public void RemoveMark(Guid documentId, ulong layerId, ulong markId)
    {
        MarkService.Current.Remove(documentId, markId);

        _markMap[documentId][layerId].Remove(markId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryMoveMark(Guid documentId, ulong layerId, int from, int to)
    {
        Get(documentId, layerId)!.TryMoveMark((ulong)from, (ulong)to);

        _markMap[documentId][layerId].Move(from, to);
    }
}