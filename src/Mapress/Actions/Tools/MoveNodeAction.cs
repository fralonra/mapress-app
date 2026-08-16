using System;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveNodeAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong MarkId;
    public required int[] NodeIndexes;

    private double _translateX;
    private double _translateY;

    private double _undoTranslateX;
    private double _undoTranslateY;

    public override void Execute()
    {
        Move(DocumentId, MarkId, NodeIndexes, _translateX, _translateY);

        _undoTranslateX -= _translateX;
        _undoTranslateY -= _translateY;
    }

    public override void Undo()
    {
        Move(DocumentId, MarkId, NodeIndexes, _undoTranslateX, _undoTranslateY);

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

    private static void Move(Guid documentId, ulong markId, int[] nodeIndexes, double x, double y)
    {
        var mark = MarkService.Current.Get(documentId, markId) ??
            throw new ApplicationException($"Cannot find mark {markId}");

        if (mark is BlockMarkModel block)
        {
            var path = block.Exterior;
            foreach (var index in nodeIndexes)
            {
                path[index] = new(path[index].X + x, path[index].Y + y);
            }

            block.Exterior = path;
        }
        else if (mark is LineMarkModel line)
        {
            var path = line.Path;
            foreach (var index in nodeIndexes)
            {
                path[index] = new(path[index].X + x, path[index].Y + y);
            }

            line.Path = path;
        }
    }
}