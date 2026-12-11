using System;
using System.Collections.Generic;
using Avalonia;
using Mapress.Models;

namespace Mapress.Services;

public sealed class HitTestService
{
    public static ulong? HitTestMark(Guid documentId, Point position)
    {
        return WorkspaceService.Current.GetDocumentViewModel(documentId)?
            .HitTest(position, SettingService.Current.Settings.HitTestTolerance);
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

        var calcThreshold = threshold / viewModel.Scale;

        if (mark is BlockMarkModel block)
        {
            int i = 0;
            var path = block.Exterior;
            for (; i < path.Length; i++)
            {
                if (HitTest(position, path[i], calcThreshold))
                {
                    return (i, path[i]);
                }
            }

            foreach (var interior in block.Interiors)
            {
                for (var j = 0; j < interior.Length; j++)
                {
                    if (HitTest(position, interior[j], calcThreshold))
                    {
                        return (i, interior[j]);
                    }

                    i++;
                }
            }
        }
        else if (mark is LineMarkModel line)
        {
            var path = line.Path;
            for (var i = 0; i < path.Length; i++)
            {
                if (HitTest(position, path[i], calcThreshold))
                {
                    return (i, path[i]);
                }
            }
        }

        return null;

        static bool HitTest(Point p1, Backend.Point p2, double threshold)
        {
            return p1.X <= p2.X + threshold && p1.X >= p2.X - threshold &&
                p1.Y <= p2.Y + threshold && p1.Y >= p2.Y - threshold;
        }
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
            int i = 0;
            var exterior = block.Exterior;
            for (; i < exterior.Length; i++)
            {
                var point = exterior[i];
                if (rect.Contains(new Point(point.X, point.Y)))
                {
                    res.Add((i, point));
                }
            }

            foreach (var interior in block.Interiors)
            {
                for (var j = 0; j < interior.Length; j++)
                {
                    var point = interior[j];
                    if (rect.Contains(new Point(point.X, point.Y)))
                    {
                        res.Add((i, point));
                    }

                    i++;
                }
            }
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