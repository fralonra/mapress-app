using System;
using System.Collections.Generic;
using Avalonia;
using Mapress.Models;

namespace Mapress.Services;

public sealed class HitTestService
{
    public HitTestService() { }

    public static ulong? HitTestMark(Guid documentId, Point position)
    {
        return WorkspaceService.Current.GetDocumentViewModel(documentId)?.HitTest(position);
    }

    public static ulong[]? HitTestMarks(Guid documentId, Rect rect)
    {
        return WorkspaceService.Current.GetDocumentViewModel(documentId)?.HitTestMany(rect);
    }

    public static (int, Backend.Point)? HitTestNode(Guid documentId, ulong markId, Point position, double threshold)
    {
        var mark = MarkService.Current.Get(documentId, markId);
        if (mark is null || (mark is not BlockMarkModel && mark is not LineMarkModel))
        {
            return null;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        if (viewModel is null)
        {
            return null;
        }

        if (mark is BlockMarkModel block)
        {
            var path = block.Exterior;
            for (var i = 0; i < path.Length; i++)
            {
                var point = path[i];
                if (position.X <= point.X + threshold && position.X >= point.X - threshold &&
                    position.Y <= point.Y + threshold && position.Y >= point.Y - threshold
                )
                {
                    return (i, point);
                }
            }
        }
        else if (mark is LineMarkModel line)
        {
            var path = line.Path;
            for (var i = 0; i < path.Length; i++)
            {
                var point = path[i];
                if (position.X <= point.X + threshold && position.X >= point.X - threshold &&
                    position.Y <= point.Y + threshold && position.Y >= point.Y - threshold
                )
                {
                    return (i, point);
                }
            }
        }

        return null;
    }

    public static (int, Backend.Point)[]? HitTestNodes(Guid documentId, ulong markId, Rect rect)
    {
        var mark = MarkService.Current.Get(documentId, markId);
        if (mark is null || (mark is not BlockMarkModel && mark is not LineMarkModel))
        {
            return null;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        if (viewModel is null)
        {
            return null;
        }

        List<(int, Backend.Point)> res = [];
        if (mark is BlockMarkModel block)
        {
            // TODO
        }
        else if (mark is LineMarkModel line)
        {
            var path = line.Path;
            for (var i = 0; i < path.Length; i++)
            {
                var point = path[i];
                if (rect.Contains(new Point(point.X, point.Y)))
                {
                    res.Add((i, point));
                }
            }
        }

        return res.Count != 0 ? [.. res] : null;
    }
}