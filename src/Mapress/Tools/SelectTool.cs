using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Common;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class SelectTool : ToolWithChangingCursorBase, IToolWithMarkNotify
{
    public const string ToolKey = "Select";

    public override string CursorKey
    {
        get
        {
            if (HoveredId is ulong hoveredId && _selectedMarks.Contains(hoveredId))
            {
                return Name + "Move";
            }
            return Name + "HitTest";
        }
    }

    private MoveAction? _action;

    private bool _isCtrlPressed;
    private bool _isDragging;

    private Point? _draggingStartPosition;
    private Point? _lastMousePosition;
    private List<ulong> _selectedMarks = [];

    [Reactive] private ulong? _hoveredId;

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

        this.WhenAnyValue(x => x.HoveredId)
            .Throttle(TimeSpan.Zero)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                if (HoveredId is ulong hoveredId && _selectedMarks.Contains(hoveredId))
                {
                    Cursor = MaterialIconKind.CursorMove;
                }
                else
                {
                    Cursor = MaterialIconKind.CursorDefault;
                }
            });
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressed = key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl);
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressed = !(key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl));
    }

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        if (!e.IsPrimary)
        {
            return;
        }

        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var position = e.Position;
        if (_isDragging)
        {
            if (_selectedMarks?.Count > 0 && _lastMousePosition is not null)
            {
                if (_action is null)
                {
                    var selectedMarks = DocumentService.Current.Get((Guid)documentId)!.SelectedMarks;
                    var label = selectedMarks.Count == 1 ? "Move mark" : "Move marks";
                    _action = new MoveAction(label)
                    {
                        DocumentId = (Guid)documentId,
                        MarkIds = [.. selectedMarks],
                    };
                }

                var lastPosition = _lastMousePosition.Value;
                if (!lastPosition.Equals(position))
                {
                    _action.Translate(
                        position.X - lastPosition.X,
                        position.Y - lastPosition.Y
                    );

                    ActionService.Current?.ExecuteCommand(_action);
                    ChoreographyService.MarkStaleBoundingBoxesCurrent();
                }
            }
            else if (_draggingStartPosition is Point startPosition)
            {
                var topLeft = new Point(
                   Math.Min(startPosition.X, position.X), Math.Min(startPosition.Y, position.Y)
               );
                var bottomRight = new Point(
                    Math.Max(startPosition.X, position.X), Math.Max(startPosition.Y, position.Y)
                );
                var rect = new AuxiliaryRect(new(topLeft, bottomRight));
                CanvasService.Current.SetToolAuxiliaries([rect]);
            }

            _lastMousePosition = position;
        }
        else
        {
            HoveredId = HitTestService.HitTestMark((Guid)documentId, position);
        }
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        var position = e.Position;
        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var id = HitTestService.HitTestMark(documentId, position);

        if (!e.IsPrimary)
        {
            if (id is ulong hitTestedId)
            {
                DocumentService.Current.DeselectAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, hitTestedId);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
                ChoreographyService.MarkStaleHighlightNodesCurrent();
                ChoreographyService.MarkStaleLineSegmentsCurrent();

                ContextMenuService.Current.Open(ContextMenuKey.OnMark);
            }
            else if (ClipboardService.Current.HasItems)
            {
                ContextMenuService.Current.Open(ContextMenuKey.ToPaste);
            }
            return;
        }

        _isDragging = true;

        _draggingStartPosition = position;
        _lastMousePosition = position;

        if (id is ulong markId)
        {
            if (_isCtrlPressed)
            {
                var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
                if (!selectedMarks.Remove(markId))
                {
                    selectedMarks.Add(markId);
                }
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
            }
            else if (!_selectedMarks.Contains(markId))
            {
                DocumentService.Current.DeselectAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, markId);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
            }
        }
        else if (!_isCtrlPressed)
        {
            DocumentService.Current.DeselectAllMarks(documentId);
            ChoreographyService.MarkStaleBoundingBoxesCurrent();
        }

        HoveredId = id;
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        if (!e.IsPrimary)
        {
            return;
        }

        if (!_isCtrlPressed && _action is null && _draggingStartPosition is Point startPosition)
        {
            var position = e.Position;
            if (Math.Abs(startPosition.X - position.X) > 1 &&
                Math.Abs(startPosition.Y - position.Y) > 1)
            {
                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var topLeft = new Point(
                        Math.Min(startPosition.X, position.X), Math.Min(startPosition.Y, position.Y)
                    );
                var bottomRight = new Point(
                    Math.Max(startPosition.X, position.X), Math.Max(startPosition.Y, position.Y)
                );
                var result = HitTestService.HitTestMarks(
                    documentId, new(topLeft, bottomRight)
                );

                DocumentService.Current.DeselectAllMarks(documentId);
                if (result is not null)
                {
                    foreach (var markId in result)
                    {
                        DocumentService.Current.SelectMark(documentId, markId);
                    }
                }
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                CanvasService.Current.SetToolAuxiliaries(null);
            }
        }

        _isDragging = false;

        _draggingStartPosition = null;
        _lastMousePosition = null;

        HoveredId = null;

        _action = null;
    }

    public void SetMarks(Guid Document, ulong[]? marks)
    {
        this.RaiseAndSetIfChanged(ref _selectedMarks, marks is null ? [] : [.. marks]);
    }
}