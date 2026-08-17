using System;
using System.Linq;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong[] MarkIds;

    private double _translateX;
    private double _translateY;

    private double _undoTranslateX;
    private double _undoTranslateY;

    public override void Execute()
    {
        Move(DocumentId, MarkIds, _translateX, _translateY);

        _undoTranslateX -= _translateX;
        _undoTranslateY -= _translateY;
    }

    public override void Undo()
    {
        Move(DocumentId, MarkIds, _undoTranslateX, _undoTranslateY);

        _translateX = -_undoTranslateX;
        _translateY = -_undoTranslateY;
        _undoTranslateX = 0;
        _undoTranslateY = 0;
    }

    public void Translate(double x, double y)
    {
        _translateX = x;
        _translateY = y;
    }

    private static void Move(Guid documentId, ulong[] markIds, double x, double y)
    {
        foreach (var markId in markIds)
        {
            var mark = MarkService.Current.Get(documentId, markId) ??
                throw new ApplicationException($"Cannot find mark {markId}");

            if (mark is BlockMarkModel) { }
            else if (mark is LabelMarkModel) { }
            else if (mark is LineMarkModel line)
            {
                var path = line.Path.ToArray();
                for (var i = 0; i < path.Length; i++)
                {
                    path[i] = new(path[i].X + x, path[i].Y + y);
                }
                line.Path = path;
            }
            else if (mark is PointMarkModel point)
            {
                var position = point.Position;
                point.Position = new(position.X + x, position.Y + y);
            }
        }
    }
}