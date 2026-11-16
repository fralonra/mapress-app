using System;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public sealed class ModifySymbolAction(string label) : ActionBase(label)
{
    private ulong? _originalSymbolId;
    private Guid? _originalSymbolSetId;

    public required Guid DocumentId;
    public required ulong MarkId;
    public required ulong SymbolId;
    public required Guid SymbolSetId;

    public override void Execute()
    {
        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");
        if (mark is not SymbolicMarkModel symbolic)
        {
            throw new ApplicationException($"Mark {MarkId} is not a symbolic mark");
        }

        if (Guid.TryParse(symbolic.SymbolSetId, out Guid symbolSetId))
        {
            _originalSymbolId = symbolic.SymbolId;
            _originalSymbolSetId = symbolSetId;
        }
        else
        {
            throw new ApplicationException($"Failed to parse symbol set Guid from string: {symbolSetId}");
        }

        symbolic.TrySetSymbolRef(SymbolSetId.ToString(), SymbolId);
    }

    public override void Undo()
    {
        if (_originalSymbolId is not ulong symbolId ||
            _originalSymbolSetId is not Guid symbolSetId)
        {
            throw new ApplicationException("ModifySymbolAction data not set");
        }

        var mark = MarkService.Current.Get(DocumentId, MarkId) ??
            throw new ApplicationException($"Cannot find mark {MarkId}");

        if (mark is SymbolicMarkModel symbolic)
        {
            symbolic.TrySetSymbolRef(symbolSetId.ToString(), symbolId);
        }
        else
        {
            throw new ApplicationException($"Mark {MarkId} is not a symbolic mark");
        }
    }
}