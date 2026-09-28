using System;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class MoveAction(string label) : ActionBase(label)
{
    private double _translateX;
    private double _translateY;

    private double _undoTranslateX;
    private double _undoTranslateY;

    public required Guid DocumentId;
    public required ulong[] MarkIds;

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

            if (mark is BlockMarkModel block)
            {
                var exterior = block.Exterior.ToArray();
                for (var i = 0; i < exterior.Length; i++)
                {
                    exterior[i] = new(exterior[i].X + x, exterior[i].Y + y);
                }
                block.Exterior = exterior;

                var interiors = block.Interiors.ToArray();
                for (var j = 0; j < interiors.Length; j++)
                {
                    var interior = interiors[j];
                    for (var i = 0; i < interior.Length; i++)
                    {
                        interior[i] = new(interior[i].X + x, interior[i].Y + y);
                    }

                    block.TrySetInterior((ulong)j, interior);
                }
            }
            else if (mark is ExternalMarkModel external)
            {
                var ext = external.External;
                if (ext.Ty is ExternalType.Image image)
                {
                    var prevPosition = image.V1;
                    var newPosition = new Point(prevPosition.X + x, prevPosition.Y + y);

                    var newExt = new External(
                        ext.Id,
                        new ExternalType.Image(newPosition)
                    );
                    external.External = newExt;
                }
            }
            else if (mark is LabelMarkModel)
            {
                var label = LabelService.Current.GetOrRegister(documentId, markId)!;
                var position = label.Position;
                if (position is LabelPosition.Static staticPosition)
                {
                    label.Position = new LabelPosition.Static(
                        new(staticPosition.V1.X + x, staticPosition.V1.Y + y)
                    );
                }
            }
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