using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ModifyBlockAction(string label) : ActionBase(label)
{
    public required Guid DocumentId;
    public required ulong MarkId;

    private Point[]? _originalPath;
    private Point[]? _pendingPath;

    public override void Execute()
    {
        if (_pendingPath is null)
        {
            throw new ApplicationException("ModifyBlockAction data not set");
        }

        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            _originalPath = model.Exterior;
            model.Exterior = _pendingPath;
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a line");
        }
    }

    public override void Undo()
    {
        if (_originalPath is null)
        {
            throw new ApplicationException("ModifyBlockAction data not set");
        }

        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            model.Exterior = _originalPath;
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a line");
        }
    }

    public void SetPath(Point[] path)
    {
        _pendingPath = path;
    }
}