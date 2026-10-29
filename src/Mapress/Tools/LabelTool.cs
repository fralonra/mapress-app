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

        var action = new LabelAction("Add label mark")
        {
            DocumentId = documentId,
            LayerId = data.Vector.Id,
            Text = "Label",
            Fill = Fill,
            Position = new LabelPosition.Static(new(position.X, position.Y)),
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
    }
}