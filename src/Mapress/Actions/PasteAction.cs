using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class PasteAction(string label) : ActionBase(label)
{
    private List<ulong>? _markIds;

    private ulong[]? _targetMarkIds;
    private Mark[]? _targetMarks;

    public required Guid DstDocumentId;
    public required Guid SrcDocumentId;
    public required ulong LayerId;

    public override void Execute()
    {
        int targetCount = 0;
        if (_targetMarkIds is not null)
        {
            targetCount += _targetMarkIds.Length;
        }
        if (_targetMarks is not null)
        {
            targetCount += _targetMarks.Length;
        }
        if (targetCount == 0)
        {
            throw new ApplicationException("PasteAction target not set");
        }

        DocumentService.Current.DeselectAllMarks(DstDocumentId);

        var dstDocument = DocumentService.Current.Get(DstDocumentId)!;

        _markIds = [];

        if (_targetMarkIds is not null)
        {
            for (var i = 0; i < _targetMarkIds.Length; i++)
            {
                var srcMarkId = _targetMarkIds[i];
                var srcMark = MarkService.Current.Get(SrcDocumentId, srcMarkId)!.Data;

                Mark newMark;
                ulong markId;
                if (_markIds.Count == targetCount)
                {
                    markId = _markIds[i];
                    newMark = dstDocument.TryCloneMark(LayerId, markId, srcMark);
                }
                else
                {
                    newMark = dstDocument.TryCloneMark(LayerId, srcMark);
                    markId = newMark.GetId();
                }

                LayerService.Current.RegisterMark(DstDocumentId, LayerId, newMark);
                DocumentService.Current.SelectMark(DstDocumentId, markId);

                if (_markIds.Count != targetCount)
                {
                    _markIds.Add(markId);
                }
            }
        }

        if (_targetMarks is not null)
        {
            for (var i = 0; i < _targetMarks.Length; i++)
            {
                var srcMark = _targetMarks[i];

                Mark newMark;
                ulong markId;
                if (_markIds.Count == targetCount)
                {
                    markId = _markIds[i];
                    newMark = dstDocument.TryCloneMark(LayerId, markId, srcMark);
                }
                else
                {
                    newMark = dstDocument.TryCloneMark(LayerId, srcMark);
                    markId = newMark.GetId();
                }

                LayerService.Current.RegisterMark(DstDocumentId, LayerId, newMark);
                DocumentService.Current.SelectMark(DstDocumentId, markId);

                if (_markIds.Count != targetCount)
                {
                    _markIds.Add(markId);
                }
            }
        }
    }

    public override void Undo()
    {
        if (_markIds is null)
        {
            throw new ApplicationException($"Failed to undo {typeof(PasteAction)} mark ids is null");
        }

        foreach (var markId in _markIds)
        {
            DocumentService.Current.TryRemoveMark(DstDocumentId, LayerId, markId);
        }
    }

    public void SetTargets(ulong[] targets)
    {
        _targetMarkIds = targets;
    }

    public void SetTargets(Mark[] targets)
    {
        _targetMarks = targets;
    }
}