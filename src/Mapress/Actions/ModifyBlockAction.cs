using System;
using System.Collections.Generic;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ModifyBlockAction(string label) : ActionBase(label)
{
    private Point[]? _originalExterior;
    private Point[]? _pendingExterior;

    private readonly Dictionary<int, Point[]> _originalInterirors = [];
    private readonly Dictionary<int, Point[]> _pendingInterirors = [];

    public required Guid DocumentId;
    public required ulong MarkId;

    public override void Execute()
    {
        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            if (_pendingExterior is not null)
            {
                _originalExterior = model.Exterior;
                model.Exterior = _pendingExterior;
            }

            foreach (var interior in _pendingInterirors)
            {
                _originalInterirors[interior.Key] = model.Interiors[interior.Key];
                model.TrySetInterior((ulong)interior.Key, interior.Value);
            }
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a block");
        }
    }

    public override void Undo()
    {
        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is BlockMarkModel model)
        {
            if (_originalExterior is not null)
            {
                model.Exterior = _originalExterior;
            }

            foreach (var interior in _originalInterirors)
            {
                model.TrySetInterior((ulong)interior.Key, interior.Value);
            }
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a block");
        }
    }

    public void SetExterior(Point[] exterior)
    {
        _pendingExterior = exterior;
    }

    public void SetInterior(int index, Point[] interior)
    {
        _pendingInterirors[index] = interior;
    }
}