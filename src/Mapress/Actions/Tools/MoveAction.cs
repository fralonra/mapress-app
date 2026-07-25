using System;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong MarkId;

    private double _translateX;
    private double _translateY;

    private double _undoTranslateX;
    private double _undoTranslateY;

    public override void Execute()
    {
        Move(DocumentId, MarkId, _translateX, _translateY);

        _undoTranslateX -= _translateX;
        _undoTranslateY -= _translateY;
    }

    public override void Undo()
    {
        Move(DocumentId, MarkId, _undoTranslateX, _undoTranslateY);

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

    private static void Move(Guid documentId, ulong markId, double x, double y)
    {
        var mark = DocumentService.Current.GetMark(documentId, markId) ??
            throw new ApplicationException($"Cannot find mark {markId}");

        if (mark.IsBlock()) { }
        else if (mark.IsLabel()) { }
        else if (mark.IsLine()) { }
        else if (mark is PointMarkModel model)
        {
            var position = model.Position;
            model.Position = new(position.X + x, position.Y + y);
        }
    }
}