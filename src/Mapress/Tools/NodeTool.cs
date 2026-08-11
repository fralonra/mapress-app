using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Input;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class NodeTool : ToolWithChangingCursorBase
{
    public const string ToolKey = "Node";

    private MoveNodeAction? _moveAction;

    private bool _isCtrlPressed;
    private bool _isDragging;
    private Point? _lastMousePosition;

    private readonly ObservableCollection<int> _nodeIndexes = [];
    public ReadOnlyObservableCollection<int> NodeIndexes { get; init; }

    public bool IsSingleNodeSelected => _nodeIndexes.Count == 1;

    [Reactive] private ulong? _hitTestedId;
    [Reactive] private int? _hoveredNodeIndex;

    public override string CursorKey
    {
        get
        {
            if (HitTestedId is not null && HoveredNodeIndex is not null)
            {
                return Name + "Move";
            }
            return Name + "HitTest";
        }
    }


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

        _nodeIndexes
            .ToObservableChangeSet()
            .Subscribe(value =>
            {
                if (HitTestedId is null)
                {
                    return;
                }

                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var mark = MarkService.Current.Get(documentId, (ulong)HitTestedId)!;
                if (mark is BlockMarkModel block)
                {
                    block.SelectedNodes.Clone(value);
                }
                else if (mark is LineMarkModel line)
                {
                    line.SelectedNodes.Clone(value);
                }
            });

        this.WhenAnyValue(
                x => x.HitTestedId,
                x => x.HoveredNodeIndex
            )
            .Throttle(TimeSpan.Zero)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(_ =>
            {
                if (HitTestedId is not null && HoveredNodeIndex is not null)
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
        if (HitTestedId is null)
        {
            return modified;
        }

        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return modified;
        }

        if (_isDragging && IsSingleNodeSelected && _lastMousePosition is not null)
        {
            _moveAction ??= new MoveNodeAction("Move node")
            {
                DocumentId = (Guid)documentId,
                MarkId = (ulong)HitTestedId,
                NodeIndex = _nodeIndexes[0]
            };

            var lastPosition = _lastMousePosition.Value;
            if (!lastPosition.Equals(position))
            {
                _moveAction.Translate(
                    position.X - lastPosition.X,
                    position.Y - lastPosition.Y
                );
                modified = true;

                ActionService.Current?.ExecuteCommand(_moveAction);
            }
        }
        else
        {
            var result = HitTestService.HitTestNode(
                (Guid)documentId, (ulong)HitTestedId, position,
                SettingService.Current.AppSettings.NodeHandleSize * 0.5
            );
            HoveredNodeIndex = result?.Item1;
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
                _nodeIndexes.Clear();
                DocumentService.Current.DeselecAllMarks(documentId);
                DocumentService.Current.SelectMark(documentId, markId);
            }
        }
        else
        {
            _nodeIndexes.Clear();
            DocumentService.Current.DeselecAllMarks(documentId);
        }

        HitTestedId = id;
        HoveredNodeIndex = null;

        _isDragging = id is not null;

        if (HitTestedId is not null)
        {
            var result = HitTestService.HitTestNode(
                documentId, (ulong)HitTestedId, position,
                SettingService.Current.AppSettings.NodeHandleSize * 0.5
            );
            HoveredNodeIndex = result?.Item1;

            if (HoveredNodeIndex is int index)
            {
                if (!_isCtrlPressed)
                {
                    _nodeIndexes.Clear();
                }
                if (!_nodeIndexes.Contains(index))
                {
                    _nodeIndexes.Add(index);
                }

                if (IsSingleNodeSelected)
                {
                    _isDragging = true;
                }
            }
        }

        return _isDragging;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _isDragging = false;
        _lastMousePosition = null;

        _moveAction = null;

        return false;
    }
}