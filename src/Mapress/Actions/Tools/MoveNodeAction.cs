using System;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveNodeAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong MarkId;
    public required int NodeIndex;

    private double _translateX;
    private double _translateY;

    private double _undoTranslateX;
    private double _undoTranslateY;

    public override void Execute()
    {
        Move(DocumentId, MarkId, NodeIndex, _translateX, _translateY);

        _undoTranslateX -= _translateX;
        _undoTranslateY -= _translateY;
    }

    public override void Undo()
    {
        Move(DocumentId, MarkId, NodeIndex, _undoTranslateX, _undoTranslateY);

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

    private static void Move(Guid documentId, ulong markId, int nodeIndex, double x, double y)
    {
        var mark = MarkService.Current.Get(documentId, markId) ??
            throw new ApplicationException($"Cannot find mark {markId}");

        if (mark.IsBlock()) { }
        else if (mark is LineMarkModel model)
        {
            var path = model.Path;
            path[nodeIndex] = new(path[nodeIndex].X + x, path[nodeIndex].Y + y);
            model.Path = path;
        }
    }
}