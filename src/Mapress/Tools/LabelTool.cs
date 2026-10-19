using System;
using Mapress.Actions;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Services;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class LabelTool : SymbolToolBase
{
    public const string ToolKey = "Label";

    [Reactive] Color _fill = new(0, 0, 0, 255);

    public LabelTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.FormatText,
        "Add label marker"
    )
    {
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null || data.Vector is null)
        {
            return;
        }

        var action = new LabelAction("Add label mark")
        {
            DocumentId = (Guid)documentId,
            LayerId = data.Vector.Id,
            Text = "Label",
            Fill = Fill,
            Position = new LabelPosition.Static(new(e.Position.X, e.Position.Y)),
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
    }
}