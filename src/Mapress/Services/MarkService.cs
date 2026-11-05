using System;
using System.Collections.Generic;
using System.Diagnostics;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class MarkService
{
    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _markMap = [];
    private readonly Dictionary<Guid, Dictionary<ulong, MarkViewModel>> _markVMMap = [];

    public static MarkService Current { get; } = new();

    private MarkService() { }

    public void DeselectAllNodes(Guid documentId, ulong markId)
    {
        var mark = Get(documentId, markId);
        if (mark is BlockMarkModel block)
        {
            block.SelectedNodes.Clear();
        }
        else if (mark is LineMarkModel line)
        {
            line.SelectedNodes.Clear();
        }
    }

    public void DeselectNode(Guid documentId, ulong markId, int index)
    {
        var mark = Get(documentId, markId);
        if (mark is BlockMarkModel block)
        {
            block.SelectedNodes.Remove(index);
        }
        else if (mark is LineMarkModel line)
        {
            line.SelectedNodes.Remove(index);
        }
    }

    public MarkModel? Get(Guid documentId, ulong markId)
    {
        return _markMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public MarkViewModel GetOrRegisterViewModel(Guid documentId, ulong markId)
    {
        MarkViewModel? vm = _markVMMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
        if (vm is not null)
        {
            if (vm.Suspended)
            {
                vm.Resume();
            }
            return vm;
        }

        var mark = Get(documentId, markId);
        if (mark is BlockMarkModel block)
        {
            vm = new BlockMarkViewModel(block);
        }
        if (mark is ExternalMarkModel external)
        {
            vm = new ExternalMarkViewModel(external);
        }
        if (mark is LabelMarkModel label)
        {
            vm = new LabelMarkViewModel(label);
        }
        if (mark is LineMarkModel line)
        {
            vm = new LineMarkViewModel(line);
        }
        if (mark is PointMarkModel point)
        {
            vm = new PointMarkViewModel(point);
        }

        if (!_markVMMap.ContainsKey(documentId))
        {
            _markVMMap.Add(documentId, []);
        }
        _markVMMap[documentId].Add(markId, vm);

        return vm;
    }

    public void Register(Guid documentId, ulong layerId, Mark mark)
    {
        MarkModel model;
        if (mark.IsBlock())
        {
            model = new BlockMarkModel(layerId, mark);
        }
        else if (mark.IsExternal())
        {
            model = new ExternalMarkModel(layerId, mark);
        }
        else if (mark.IsLabel())
        {
            model = new LabelMarkModel(layerId, mark);
        }
        else if (mark.IsLine())
        {
            model = new LineMarkModel(layerId, mark);
        }
        else if (mark.IsPoint())
        {
            model = new PointMarkModel(layerId, mark);
        }
        else
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        if (!_markMap.ContainsKey(documentId))
        {
            _markMap.Add(documentId, []);
        }
        _markMap[documentId].Add(model.Id, model);
    }

    public void Remove(Guid documentId, ulong markId)
    {
        LabelService.Current.Remove(documentId, markId);

        _markMap[documentId].Remove(markId);
        _markVMMap.GetValueOrDefault(documentId)?.Remove(markId);
    }

    public void SelectNode(Guid documentId, ulong markId, int index)
    {
        var mark = Get(documentId, markId);
        if (mark is BlockMarkModel block)
        {
            if (!block.SelectedNodes.Contains(index))
            {
                block.SelectedNodes.Add(index);
            }
        }
        else if (mark is LineMarkModel line)
        {
            if (!line.SelectedNodes.Contains(index))
            {
                line.SelectedNodes.Add(index);
            }
        }
    }
}