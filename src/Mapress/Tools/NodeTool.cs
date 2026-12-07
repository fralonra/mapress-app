using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Input;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class NodeTool : ToolWithChangingCursorBase, IToolWithMarkNotify
{
    public const string ToolKey = "Node";

    public override string CursorKey
    {
        get
        {
            if (MarkId is not null && HoveredNodeIndex is not null)
            {
                return Name + "Move";
            }
            return Name + "HitTest";
        }
    }
    public override string DetailedTip => $"{ToolTip}. Hold (Ctrl) to select multiple nodes.";

    private IDisposable? _documentPipeline;
    private IDisposable? _selectedMarksPipeline;
    private IDisposable? _selectedNodesPipeline;

    private MoveNodeAction? _action;

    private bool _isCtrlPressing;
    private bool _isDragging;

    private Point? _draggingStartPosition;
    private Point? _lastMousePosition;

    private ObservableCollection<int>? _internalNodeIndexes;
    private readonly ObservableCollectionExtended<int> _nodeIndexes = [];
    public ReadOnlyObservableCollection<int> NodeIndexes { get; }

    [Reactive] private int? _hoveredNodeIndex;
    [Reactive] private ulong? _markId;

    public NodeTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Canvas,
        MaterialIconKind.VectorPointEdit,
        "Edit nodes"
    )
    {
        DisplayLineSegments = true;

        NodeIndexes = new(_nodeIndexes);

        this.WhenAnyValue(x => x.MarkId)
            .Subscribe(value =>
            {
                _selectedNodesPipeline?.Dispose();
                _selectedNodesPipeline = null;

                _internalNodeIndexes?.Clear();

                HoveredNodeIndex = null;

                if (value is null)
                {
                    _internalNodeIndexes = null;
                    _nodeIndexes.Clear();
                }
                else
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var mark = MarkService.Current.Get(documentId, (ulong)value)!;
                    if (mark is BlockMarkModel block)
                    {
                        _internalNodeIndexes = block.SelectedNodes;
                    }
                    else if (mark is LineMarkModel line)
                    {
                        _internalNodeIndexes = line.SelectedNodes;
                    }

                    if (_internalNodeIndexes is not null)
                    {
                        _selectedNodesPipeline = _internalNodeIndexes
                            .ToObservableChangeSet()
                            .Subscribe(value =>
                            {
                                // Why clone not work here?
                                _nodeIndexes.Clear();
                                foreach (var index in _internalNodeIndexes)
                                {
                                    _nodeIndexes.Add(index);
                                }
                            });
                    }
                }

                ChoreographyService.MarkStaleLineSegmentsCurrent();
                ChoreographyService.MarkStaleLineSegmentsCurrent();
            });
        this.WhenAnyValue(x => x.HoveredNodeIndex)
            .Subscribe(value =>
            {
                if (MarkId is null)
                {
                    return;
                }

                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var mark = MarkService.Current.Get(documentId, (ulong)MarkId)!;
                if (mark is BlockMarkModel block)
                {
                    block.HighlightNode = value;
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
                }
                else if (mark is LineMarkModel line)
                {
                    line.HighlightNode = value;
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
                }
            });
        this.WhenAnyValue(
                x => x.MarkId,
                x => x.HoveredNodeIndex
            )
            .Throttle(TimeSpan.Zero)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                if (MarkId is not null && HoveredNodeIndex is not null)
                {
                    Cursor = MaterialIconKind.CursorMove;
                }
                else
                {
                    Cursor = MaterialIconKind.CursorDefault;
                }
            });
    }

    public override void OnActivated()
    {
        base.OnActivated();

        _documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                _selectedMarksPipeline?.Dispose();
                _selectedMarksPipeline = null;

                if (value is not Guid documentId)
                {
                    MarkId = null;
                    return;
                }

                var document = WorkspaceService.Current.CurrentDocument!;
                _selectedMarksPipeline = document.SelectedMarks
                    .ToObservableChangeSet()
                    .ToCollection()
                    .Subscribe(value =>
                    {
                        SetMarks(documentId, [.. value]);

                        ChoreographyService.MarkStaleHighlightNodesCurrent();
                        ChoreographyService.MarkStaleLineSegmentsCurrent();
                    });
            });
    }

    public override void OnDeactivated()
    {
        base.OnDeactivated();

        _documentPipeline?.Dispose();
        _selectedMarksPipeline?.Dispose();
        _selectedNodesPipeline?.Dispose();
        _documentPipeline = null;
        _selectedMarksPipeline = null;
        _selectedNodesPipeline = null;

        _action = null;

        _isCtrlPressing = false;
        _isDragging = false;

        _draggingStartPosition = null;
        _lastMousePosition = null;

        _internalNodeIndexes?.Clear();

        MarkId = null;

        CanvasService.Current.SetToolAuxiliaries(null);
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressing = key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl);
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressing = false;
    }

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        if (MarkId is null)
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
            if (NodeIndexes.Count > 0 && _lastMousePosition is not null)
            {
                if (_action is null)
                {
                    var label = _internalNodeIndexes!.Count == 1 ? "Move node" : "Move nodes";
                    _action = new MoveNodeAction(label)
                    {
                        DocumentId = (Guid)documentId,
                        MarkId = (ulong)MarkId,
                        NodeIndexes = [.. _internalNodeIndexes!]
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
                    ChoreographyService.MarkStaleLineSegmentsCurrent();
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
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
            var result = HitTestService.HitTestNode(
               (Guid)documentId, (ulong)MarkId, position,
               SettingService.Current.Settings.NodeHandleSize * 0.5
           );
            HoveredNodeIndex = result?.Item1;
        }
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
                ChoreographyService.MarkStaleHighlightNodesCurrent();
                ChoreographyService.MarkStaleLineSegmentsCurrent();
            }
            return;
        }

        _isDragging = true;

        _draggingStartPosition = position;
        _lastMousePosition = position;

        if (MarkId is ulong markId)
        {
            var result = HitTestService.HitTestNode(
                documentId, markId, position,
                SettingService.Current.Settings.NodeHandleSize * 0.5
            );

            var newIndex = result?.Item1;
            if (newIndex is int index)
            {
                if (_isCtrlPressing)
                {
                    if (_nodeIndexes.Contains(index))
                    {
                        _internalNodeIndexes!.Remove(index);
                    }
                    else
                    {
                        _internalNodeIndexes!.Add(index);
                    }
                }
                else if (!_nodeIndexes!.Contains(index))
                {
                    _internalNodeIndexes!.Clear();
                    _internalNodeIndexes!.Add(index);
                }
            }
            else if (!_isCtrlPressing)
            {
                _internalNodeIndexes?.Clear();
            }
        }
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        var position = e.Position;

        if (MarkId is ulong markId && NodeIndexes.Count == 0 && !_isCtrlPressing &&
            _draggingStartPosition is Point startPosition)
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
                var result = HitTestService.HitTestNodes(
                    documentId, markId, new(topLeft, bottomRight)
                );

                _internalNodeIndexes?.Clear();

                if (result is not null && result.Length > 0)
                {
                    foreach (var item in result)
                    {
                        _internalNodeIndexes!.Add(item.Item1);
                    }
                }
            }
        }

        if (NodeIndexes.Count == 0)
        {
            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            var id = HitTestService.HitTestMark(documentId, position);
            if (id != MarkId)
            {
                DocumentService.Current.DeselectAllMarks(documentId);
                if (id is ulong hitTestedId)
                {
                    DocumentService.Current.SelectMark(documentId, hitTestedId);
                }
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
                ChoreographyService.MarkStaleHighlightNodesCurrent();
                ChoreographyService.MarkStaleLineSegmentsCurrent();
            }

            MarkId = id;
        }

        _isDragging = false;

        _draggingStartPosition = null;
        _lastMousePosition = null;

        _action = null;

        CanvasService.Current.SetToolAuxiliaries(null);
    }

    public void SetMarks(Guid documentId, ulong[]? marks)
    {
        if (marks is null || marks.Length != 1)
        {
            MarkId = null;
            return;
        }

        if (marks[0] is ulong id)
        {
            if (MarkId == id)
            {
                return;
            }

            MarkId = id;
            return;
        }

        MarkId = null;
    }
}