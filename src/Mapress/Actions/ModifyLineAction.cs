using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ModifyLineAction(string label) : ActionBase(label)
{
    private Point[]? _originalPath;
    private Point[]? _pendingPath;

    public required Guid DocumentId;
    public required ulong MarkId;

    public override void Execute()
    {
        if (_pendingPath is null)
        {
            throw new ApplicationException("ModifyLineAction data not set");
        }

        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is LineMarkModel model)
        {
            _originalPath = model.Path;
            model.Path = _pendingPath;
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
            throw new ApplicationException("ModifyLineAction data not set");
        }

        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is LineMarkModel model)
        {
            model.Path = _originalPath;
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