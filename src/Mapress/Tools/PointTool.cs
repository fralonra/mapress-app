using System;
using Mapress.Actions;
using Mapress.Common;
using Mapress.Services;
using Material.Icons;

namespace Mapress.Tools;

public sealed class PointTool : SymbolToolBase
{
    public const string ToolKey = "Point";

    public static bool AddLabelToNewMark { get; set; }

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
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var position = e.Position;
        if (!e.IsPrimary)
        {
            var hoveredMarkId = ContextMenuService.Current.OpenWithMarkCheck(ContextMenuKey.OnCanvas, position);
            if (hoveredMarkId is ulong hitTestedId)
            {
                DocumentService.Current.DeselectAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, hitTestedId);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
            }
            return;
        }

        if (data.Vector is null)
        {
            return;
        }

        var action = new PointAction("Add point")
        {
            DocumentId = documentId,
            LayerId = data.Vector.Id,
            Position = position,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
    }
}