
using System;
using System.Collections.Generic;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LabelService
{
    private readonly Dictionary<Guid, Dictionary<ulong, LabelModel>> _labelMap = [];

    public static LabelService Current { get; } = new();

    private LabelService() { }

    public LabelModel? Get(Guid documentId, ulong markId)
    {
        return _labelMap.GetValueOrDefault(documentId)?.GetValueOrDefault(markId);
    }

    public LabelModel? GetOrRegister(Guid documentId, ulong markId)
    {
        var data = Get(documentId, markId);
        if (data is not null)
        {
            return data;
        }

        var mark = DocumentService.Current.GetMark(documentId, markId);
        var label = mark?.GetLabel();
        if (label is null)
        {
            return null;
        }

        var model = new LabelModel(label);
        Register(documentId, markId, model);
        return model;
    }

    public void Register(Guid documentId, ulong markId, LabelModel data)
    {
        if (!_labelMap.ContainsKey(documentId))
        {
            _labelMap.Add(documentId, []);
        }
        var labels = _labelMap[documentId];

        labels.Add(markId, data);
    }

    public void Remove(Guid documentId, ulong markId)
    {
        _labelMap.GetValueOrDefault(documentId)?.Remove(markId);
    }
}