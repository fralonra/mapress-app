using System;
using Avalonia;
using Mapress.Actions;
using Mapress.Common;
using Mapress.Services;
using Material.Icons;

namespace Mapress.Tools;

public sealed class PointTool : SymbolToolBase
{
    public const string ToolKey = "Point";

    public PointTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.MapMarker,
        "Add point marker"
    )
    {
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null || data.Vector is null)
        {
            return;
        }

        var action = new PointAction("Add point")
        {
            DocumentId = (Guid)documentId,
            LayerId = data.Vector.Id,
            Position = e.Position,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
    }
}