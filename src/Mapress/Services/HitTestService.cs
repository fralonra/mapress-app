using System;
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

    public static (int, Backend.Point)? HitTestNode(Guid documentId, ulong markId, Point position, double threshold)
    {
        var mark = MarkService.Current.Get(documentId, markId);
        if (mark is null)
        {
            return null;
        }

        {
            if (mark is BlockMarkModel model)
            {
                // TODO
            }
        }

        {
            if (mark is LineMarkModel model)
            {
                var path = model.Path;
                for (var i = 0; i < path.Length; i++)
                {
                    var point = path[i];
                    if (position.X <= point.X + threshold && position.X >= point.X - threshold &&
                        position.Y <= point.Y + threshold && position.Y >= point.Y - threshold)
                    {
                        return (i, point);
                    }
                }
            }
        }

        return null;
    }
}