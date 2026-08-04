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
    private readonly Dictionary<Guid, Dictionary<ulong, LayerModel>> _layerMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, ObservableCollection<ulong>>> _markMap = [];

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public LayerModel? Get(Guid documentId, ulong id)
    {
        return _layerMap.GetValueOrDefault(documentId)?.GetValueOrDefault(id);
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

        if (!_markMap.ContainsKey(documentId))
        {
            _markMap.Add(documentId, []);
        }

        if (model is VectorLayerModel vm)
        {
            foreach (var mark in vm.TryGetMarks())
            {
                MarkService.Current.Register(documentId, model.Id, mark);
            }
        }

        return model.Id;
    }

    public void Remove(Guid documentId, ulong id)
    {
        _layerMap[documentId].Remove(id);

        MarkService.Current.RemoveFromLayer(documentId, id);
    }
}