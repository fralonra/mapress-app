using System;
using System.Collections.Generic;
using Mapress.Common;

namespace Mapress.Services;

public sealed class ClipboardService : NotifyPropChanged
{
    private Guid? _documentId;
    private readonly List<ulong> _markIds = [];

    public bool HasItems => _documentId is not null && _markIds.Count > 0;

    public static ClipboardService Current { get; } = new();

    private ClipboardService()
    {
    }

    public (Guid, ulong[])? GetSource()
    {
        if (!HasItems)
        {
            return null;
        }

        var markIds = _markIds.ToArray();

        _markIds.Clear();
        OnPropChanged(nameof(HasItems));

        return ((Guid)_documentId!, markIds);
    }

    public void SetSource(Guid documentId, ulong[] markIds)
    {
        if (markIds.Length == 0)
        {
            return;
        }

        _documentId = documentId;

        _markIds.Clear();
        foreach (var markId in markIds)
        {
            _markIds.Add(markId);
        }

        OnPropChanged(nameof(HasItems));
    }
}