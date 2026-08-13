using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class SelectTool : ToolWithChangingCursorBase, IToolWithMarkNotify
{
    public const string ToolKey = "Select";

    private MoveAction? _action;

    private bool _isCtrlPressed;
    private bool _isDragging;

    private Point? _draggingStartPosition;
    private Point? _lastMousePosition;
    private List<ulong> _selectedMarks = [];

    [Reactive] private ulong? _hoveredId;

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
                x => x._selectedMarks,
                x => x.HoveredId
            )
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

    public override bool OnMotion(Point position, ToolData data)
    {
        var modified = false;

        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return modified;
        }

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
                    modified = true;

                    ActionService.Current?.ExecuteCommand(_action);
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

                modified = true;
            }

            _lastMousePosition = position;
        }
        else
        {
            HoveredId = HitTestService.HitTestMark((Guid)documentId, position);
        }

        return modified;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _isDragging = true;

        _draggingStartPosition = position;
        _lastMousePosition = position;

        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var id = HitTestService.HitTestMark(documentId, position);
        if (id is ulong markId)
        {
            if (_isCtrlPressed)
            {
                var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
                if (!selectedMarks.Remove(markId))
                {
                    selectedMarks.Add(markId);
                }
            }
            else if (!_selectedMarks.Contains(markId))
            {
                DocumentService.Current.DeselecAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, markId);
            }
        }
        else if (!_isCtrlPressed)
        {
            DocumentService.Current.DeselecAllMarks(documentId);
        }

        HoveredId = id;

        return false;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        var modified = false;
        if (!_isCtrlPressed && _draggingStartPosition is Point startPosition)
        {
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

                DocumentService.Current.DeselecAllMarks(documentId);

                if (result is not null)
                {
                    foreach (var markId in result)
                    {
                        DocumentService.Current.SelectMark(documentId, markId);
                    }
                }

                CanvasService.Current.SetToolAuxiliaries(null);
            }
        }

        _isDragging = false;

        _draggingStartPosition = null;
        _lastMousePosition = null;

        HoveredId = null;

        _action = null;

        return modified;
    }

    public void SetMarks(Guid Document, ulong[]? marks)
    {
        this.RaiseAndSetIfChanged(ref _selectedMarks, marks is null ? [] : [.. marks]);
    }
}