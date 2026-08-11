using System;
using System.Reactive.Linq;
using Avalonia;
using Mapress.Actions;
using Mapress.Services;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class SelectTool : ToolWithChangingCursorBase
{
    public const string ToolKey = "Select";

    private MoveAction? _action;

    private bool _isDragging;
    private Point? _lastMousePosition;

    [Reactive] private ulong? _hitTestedId;
    [Reactive] private ulong? _hoveredId;

    public override string CursorKey
    {
        get
        {
            if (HitTestedId is not null && HitTestedId == HoveredId)
            {
                return Name + "Move";
            }
            return Name + "HitTest";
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

        this.WhenAnyValue(
                x => x.HitTestedId,
                x => x.HoveredId
            )
            .Throttle(TimeSpan.Zero)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                if (HitTestedId is not null && HitTestedId == HoveredId)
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
        if (HitTestedId is null)
        {
            return modified;
        }

        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return modified;
        }

        if (_isDragging && _lastMousePosition is not null)
        {
            _action ??= new MoveAction("Move object")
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
            HoveredId = HitTestService.HitTestMark((Guid)documentId, position);
        }

        _lastMousePosition = position;
        return modified;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _lastMousePosition = position;

        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var id = HitTestService.HitTestMark(documentId, position);
        if (id is ulong markId)
        {
            if (markId != HitTestedId)
            {
                DocumentService.Current.DeselecAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, markId);
            }
        }
        else
        {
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

        HitTestedId = null;
        HoveredId = null;

        _action = null;

        return false;
    }
}