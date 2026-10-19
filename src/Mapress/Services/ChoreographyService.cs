using System;
using Mapress.Common;

namespace Mapress.Services;

public sealed class ChoreographyService : NotifyPropChanged
{
    public static void MarkDirty(Guid documentId)
    {
        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.MarkDirty();
        viewModel?.RequestRedraw();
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
        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.MarkStaleBoundingBoxes();
        viewModel?.RequestRedraw();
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
        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.MarkStaleHighlightNodes();
        viewModel?.RequestRedraw();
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
        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.MarkStaleLineSegments();
        viewModel?.RequestRedraw();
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
        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.RequestRedraw();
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