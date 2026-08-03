using System;
using System.Reactive.Linq;
using Avalonia;
using Mapress.Actions;
using Mapress.Services;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public enum SelectMode
{
    HitTest,
    Move,
}

public sealed partial class SelectTool : ToolWithChangingCursorBase
{
    public const string ToolKey = "Select";

    private MoveAction? _action;

    private bool _isDragging;
    private Point? _lastMousePosition;

    [Reactive] private ulong? _hitTestedId;
    [Reactive] private ulong? _hoveredId;
    [Reactive] private SelectMode _mode = SelectMode.HitTest;

    public override string CursorKey
    {
        get
        {
            if (Mode == SelectMode.Move && HoveredId == HitTestedId)
            {
                return Name + SelectMode.Move.ToString();
            }
            return Name + SelectMode.HitTest.ToString();
        }
    }

    public SelectTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Canvas,
        MaterialIconKind.CursorDefault,
        "Select and move objects"
    )
    {
        CursorNeedReticle = false;
        CursorOffset = PixelPoint.Origin;
        DisplayLineSegments = true;

        this.WhenAnyValue(x => x.HitTestedId)
            .Subscribe(value =>
            {
                if (value is null)
                {
                    Mode = SelectMode.HitTest;
                }
                else
                {
                    Mode = SelectMode.Move;
                }
            });
        this.WhenAnyValue(
                x => x.HitTestedId,
                x => x.HoveredId,
                x => x.Mode
            )
            .Throttle(TimeSpan.Zero)
            .Subscribe(_ =>
            {
                if (Mode == SelectMode.Move && HoveredId == HitTestedId)
                {
                    Cursor = MaterialIconKind.CursorMove;
                }
                else
                {
                    Cursor = MaterialIconKind.CursorDefault;
                }
            });
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        var modified = false;
        if (Mode != SelectMode.Move)
        {
            return modified;
        }

        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return modified;
        }

        if (_isDragging && HitTestedId is not null && _lastMousePosition is not null)
        {
            _action ??= new MoveAction("Move Objects")
            {
                DocumentId = (Guid)documentId,
                MarkId = (ulong)HitTestedId,
            };

            var lastPosition = _lastMousePosition.Value;
            if (!lastPosition.Equals(position))
            {
                _action.Translate(
                    position.X - lastPosition.X,
                    position.Y - lastPosition.Y
                );
                modified = true;

                ActionService.Current?.ExecuteCommand(_action);
            }
        }
        else
        {
            HoveredId = HitTest(position);
        }

        _lastMousePosition = position;
        return modified;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _lastMousePosition = position;

        var id = HitTest(position);
        if (id is ulong markId)
        {
            if (markId != HitTestedId)
            {
                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                DocumentService.Current.DeselecAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, markId);
            }
        }
        else
        {
            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            DocumentService.Current.DeselecAllMarks(documentId);
        }

        HitTestedId = id;
        HoveredId = id;

        _isDragging = id is not null;
        return _isDragging;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _isDragging = false;
        _lastMousePosition = null;

        _action = null;

        return false;
    }

    private static ulong? HitTest(Point position)
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return null;
        }

        return workspace.GetDocumentViewModel((Guid)documentId)?.HitTest(position);
    }
}