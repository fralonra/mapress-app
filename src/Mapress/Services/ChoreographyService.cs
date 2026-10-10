using System;
using System.Collections.Generic;
using Avalonia;
using Mapress.Common;
using Mapress.Models;
using Mapress.Tool;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class ChoreographyService : NotifyPropChanged
{
    public static void MarkDirty(Guid documentId)
    {
        var vm = WorkspaceService.Current.GetDocumentViewModel(documentId);
        vm?.MarkDirty();
        vm?.RequestRedraw();
    }

    public static void MarkDirtyCurrent()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is Guid id)
        {
            MarkDirty(id);
        }
    }

    public static void MarkStaleBoundingBoxes(Guid documentId)
    {
        var vm = WorkspaceService.Current.GetDocumentViewModel(documentId);
        vm?.MarkStaleBoundingBoxes();
        vm?.RequestRedraw();
    }

    public static void MarkStaleBoundingBoxesCurrent()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is Guid id)
        {
            MarkStaleBoundingBoxes(id);
        }
    }

    public static void MarkStaleHighlightNodes(Guid documentId)
    {
        var vm = WorkspaceService.Current.GetDocumentViewModel(documentId);
        vm?.MarkStaleHighlightNodes();
        vm?.RequestRedraw();
    }

    public static void MarkStaleHighlightNodesCurrent()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is Guid id)
        {
            MarkStaleHighlightNodes(id);
        }
    }

    public static void MarkStaleLineSegments(Guid documentId)
    {
        var vm = WorkspaceService.Current.GetDocumentViewModel(documentId);
        vm?.MarkStaleLineSegments();
        vm?.RequestRedraw();
    }

    public static void MarkStaleLineSegmentsCurrent()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is Guid id)
        {
            MarkStaleLineSegments(id);
        }
    }

    public static void RequestRedraw(Guid documentId)
    {
        var vm = WorkspaceService.Current.GetDocumentViewModel(documentId);
        vm?.RequestRedraw();
    }

    public static void RequestRedrawCurrent()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is Guid id)
        {
            RequestRedraw(id);
        }
    }
}