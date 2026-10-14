using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class PasteAction(string label) : ActionBase(label)
{
    private List<ulong>? _markIds;

    public required Guid DstDocumentId;
    public required Guid SrcDocumentId;

    public required ulong LayerId;
    public required ulong[] MarkIds;

    public override void Execute()
    {
        DocumentService.Current.DeselectAllMarks(DstDocumentId);

        var dstDocument = DocumentService.Current.Get(DstDocumentId)!;

        _markIds ??= [];

        for (var i = 0; i < MarkIds.Length; i++)
        {
            var srcMarkId = MarkIds[i];
            var srcMark = MarkService.Current.Get(SrcDocumentId, srcMarkId)!.Data;

            Mark newMark;
            ulong markId;
            if (_markIds.Count == MarkIds.Length)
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

            if (_markIds.Count != MarkIds.Length)
            {
                _markIds.Add(markId);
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
}