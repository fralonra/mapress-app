using System;
using Avalonia;
using Mapress.Actions;
using Mapress.Services;
using Material.Icons;

namespace Mapress.Tools;

public sealed class PointTool : ToolBase
{
    public const string ToolKey = "Point";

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

    public PointTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.MapMarker,
        "Add point marker"
    )
    {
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

        var action = new PointAction("Add mark")
        {
            DocumentId = (Guid)documentId,
            LayerId = data.Vector.Id,
            LayerUId = (Guid)workspace.CurrentLayerId!,
            Position = position,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };

        ActionService.Current?.ExecuteCommand(action);

        return true;
    }
}