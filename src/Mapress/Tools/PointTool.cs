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
        var document = workspace.CurrentDocument;
        if (document is null)
        {
            return false;
        }

        var layer = workspace.CurrentLayer;
        if (layer is null || !layer.IsVector())
        {
            return false;
        }

        var action = new PointAction("Add mark")
        {
            Document = document,
            LayerId = layer.Id,
            LayerUId = (Guid)workspace.CurrentLayerId!,
            Position = position,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };

        ActionService.Current?.ExecuteCommand(action);

        return true;
    }
}