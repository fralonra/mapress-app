using System;
using System.Collections.Generic;
using System.Diagnostics;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class MarkService
{
    private readonly Dictionary<Guid, Dictionary<ulong, MarkModel>> _documentMarkMap = [];

    public static MarkService Current { get; } = new();

    private MarkService() { }

    public MarkModel? Get(Guid documentId, ulong markId)
    {
        return _documentMarkMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public void Register(Guid documentId, Mark mark)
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

        if (!_documentMarkMap.ContainsKey(documentId))
        {
            _documentMarkMap.Add(documentId, []);
        }
        _documentMarkMap[documentId].Add(model.Id, model);
    }

    public void Remove(Guid documentId, ulong markId)
    {
        _documentMarkMap[documentId].Remove(markId);

        LabelService.Current.Remove(documentId, markId);
    }
}