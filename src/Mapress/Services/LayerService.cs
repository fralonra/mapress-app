using System;
using System.Collections.Generic;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class LayerService
{
    private readonly Dictionary<Guid, Dictionary<ulong, LayerModel>> _layerMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, LayerViewModel>> _layerVMMap = [];

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public LayerModel? Get(Guid documentId, ulong layerId)
    {
        return _layerMap.GetValueOrDefault(documentId)?.GetValueOrDefault(layerId);
    }

    public LayerViewModel GetOrRegisterViewModel(Guid documentId, ulong layerId)
    {
        LayerViewModel? vm = _layerVMMap.GetValueOrDefault(documentId)?.GetValueOrDefault(layerId);
        if (vm is not null)
        {
            if (vm.Suspended)
            {
                vm.Resume();
            }
            return vm;
        }

        if (Get(documentId, layerId)!.IsRaster())
        {
            vm = new RasterLayerViewModel(documentId, layerId);
        }
        else
        {
            vm = new VectorLayerViewModel(documentId, layerId);
        }

        if (!_layerVMMap.ContainsKey(documentId))
        {
            _layerVMMap.Add(documentId, []);
        }
        _layerVMMap[documentId].Add(layerId, vm);

        return vm;
    }

    public ulong Register(Guid documentId, Layer data)
    {
        LayerModel model;
        if (data.IsRaster())
        {
            model = new RasterLayerModel(documentId, data);
        }
        else
        {
            model = new VectorLayerModel(documentId, data);
        }

        if (!_layerMap.ContainsKey(documentId))
        {
            _layerMap.Add(documentId, []);
        }
        _layerMap[documentId].Add(model.Id, model);

        Serilog.Log.Information($"Register: {typeof(LayerModel)} {model.Id}");

        if (model is VectorLayerModel vm)
        {
            foreach (var mark in vm.TryGetMarks())
            {
                RegisterMark(documentId, model.Id, mark);
            }
        }

        return model.Id;
    }

    public void RegisterMark(Guid documentId, ulong layerId, Mark mark)
    {
        MarkService.Current.Register(documentId, layerId, mark);

        var model = (VectorLayerModel)Get(documentId, layerId)!;
        model.Marks.Add(mark.GetId());
    }

    public void RegisterMarkAtIndex(Guid documentId, ulong layerId, int index, Mark mark)
    {
        MarkService.Current.Register(documentId, layerId, mark);

        var model = (VectorLayerModel)Get(documentId, layerId)!;
        model.Marks.Insert(index, mark.GetId());
    }

    public void Remove(Guid documentId, ulong layerId)
    {
        var layer = Get(documentId, layerId);
        if (layer is VectorLayerModel model)
        {
            foreach (var markId in model.Marks.ToArray())
            {
                RemoveMark(documentId, layerId, markId);
            }
        }

        _layerMap[documentId].Remove(layerId);
        _layerVMMap.GetValueOrDefault(documentId)?.Remove(layerId);
    }

    public void RemoveMark(Guid documentId, ulong layerId, ulong markId)
    {
        MarkService.Current.Remove(documentId, markId);

        var model = (VectorLayerModel)Get(documentId, layerId)!;
        model.Marks.Remove(markId);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryMoveMark(Guid documentId, ulong layerId, int from, int to)
    {
        var model = (VectorLayerModel)Get(documentId, layerId)!;

        var markId = model.Marks[from];
        DocumentService.Current.Get(documentId)!.MarkToBeSelected = markId;

        model.TryMoveMark((ulong)from, (ulong)to);
        model.Marks.Move(from, to);
    }
}