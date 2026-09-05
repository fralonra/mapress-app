using System;
using System.Collections.Generic;
using System.Diagnostics;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class MarkService
{
    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _markMap = [];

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

    public void Register(Guid documentId, Mark mark)
    {
        MarkModel model;
        if (mark.IsBlock())
        {
            model = new BlockMarkModel(mark);
        }
        else if (mark.IsExternal())
        {
            model = new ExternalMarkModel(mark);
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