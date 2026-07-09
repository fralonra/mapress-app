using System;
using Avalonia;
using Mapress.Services;
using Material.Icons;

namespace Mapress.Tools;

public sealed class SelectTool : ToolBase
{
    public SelectTool() : base(
        "Select",
        ToolKind.Vector,
        RequestedData.None,
        MaterialIconKind.CursorDefault,
        "Select and move objects"
    )
    {
        CursorNeedReticle = false;
        CursorOffset = PixelPoint.Origin;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return false;
        }

        return workspace.GetDocumentViewModel((Guid)documentId)?.HitTest(position) ?? false;
    }
}