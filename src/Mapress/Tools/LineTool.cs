using System;
using Avalonia;
using Mapress.Actions;
using Mapress.Services;
using Material.Icons;

namespace Mapress.Tools;

public sealed class LineTool : ToolBase
{
    public const string ToolKey = "Line";

    private LineAction? _action;

    public ulong? SymbolId;
    public Guid? SymbolSetId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                SymbolId = null;
            }
        }
    }

    public LineTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.VectorLine,
        "Add line marker"
    )
    {
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_action is null)
        {
            return false;
        }

        return Apply(position);
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return false;
        }

        if (data.Vector is null)
        {
            return false;
        }

        _action = new LineAction("Add line")
        {
            DocumentId = (Guid)documentId,
            LayerId = data.Vector.Id,
            LayerUId = (Guid)workspace.CurrentLayerId!,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };
        _action.AddPoint(position);

        return false;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        var redrawn = false;
        if (_action is not null)
        {
            redrawn = Apply(position);
        }

        _action = null;

        return redrawn;
    }

    private bool Apply(Point position)
    {
        var modified = false;
        if (_action is null)
        {
            return modified;
        }

        modified = _action.AddPoint(position);

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(_action);
        }

        return modified;
    }
}