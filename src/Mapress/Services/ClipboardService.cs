using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Services;

public sealed class ClipboardService : NotifyPropChanged
{
    private Guid? _documentId;
    private readonly List<ulong> _markIds = [];
    private readonly List<Mark> _marks = [];

    public bool HasItems => _documentId is not null && (_markIds.Count > 0 || _marks.Count > 0);

    public static ClipboardService Current { get; } = new();

    private ClipboardService()
    {
    }

    public (Guid, ulong[]?, Mark[]?)? GetSource()
    {
        if (!HasItems)
        {
            return null;
        }

        ulong[]? markIds = null;
        if (_markIds.Count > 0)
        {
            markIds = [.. _markIds];
        }

        Mark[]? marks = null;
        if (_marks.Count > 0)
        {
            marks = [.. _marks];
        }

        _markIds.Clear();
        _marks.Clear();

        OnPropChanged(nameof(HasItems));

        return ((Guid)_documentId!, markIds, marks);
    }

    public void SetSource(Guid documentId, ulong[] markIds)
    {
        if (markIds.Length == 0)
        {
            return;
        }

        _documentId = documentId;

        _markIds.Clear();
        _marks.Clear();
        foreach (var markId in markIds)
        {
            _markIds.Add(markId);
        }

        OnPropChanged(nameof(HasItems));
    }

    public void SetSource(Guid documentId, Mark[] marks)
    {
        if (marks.Length == 0)
        {
            return;
        }

        _documentId = documentId;

        _markIds.Clear();
        _marks.Clear();
        foreach (var mark in marks)
        {
            _marks.Add(mark);
        }

        OnPropChanged(nameof(HasItems));
    }
}