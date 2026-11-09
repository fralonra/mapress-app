using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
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

public sealed partial class BlockTool : SymbolToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Block";

    private IDisposable? _documentPipeline;
    private IDisposable? _selectedMarksPipeline;

    private BlockAction? _action;

    private bool _isCtrlPressed;
    private bool _isPointerPressed;

    private Point? _startPoint;
    private Point? _straightBlockStartPoint;

    private ulong? _interiorIndex;

    private readonly ObservableCollection<Point> _auxiliaryPath = [];

    [Reactive] private bool _isInteriorMode;
    [Reactive] private ulong? _markId;

    public BlockTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.VectorSquare,
        "Add block marker"
    )
    {
        DisplayLineSegments = true;

        this.WhenAnyValue(x => x.MarkId)
            .Subscribe(value => IsInteriorMode = false);

        _auxiliaryPath
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                var canvas = CanvasService.Current;
                if (value.Count < 2)
                {
                    canvas.SetToolAuxiliaries(null);
                }
                else
                {
                    var line = new AuxiliaryLine([.. value]);
                    canvas.SetToolAuxiliaries([line]);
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
                if (value is not Guid documentId)
                {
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
        _documentPipeline = null;
        _selectedMarksPipeline = null;

        _action = null;

        _isCtrlPressed = false;
        _isPointerPressed = false;

        _startPoint = null;
        _straightBlockStartPoint = null;

        MarkId = null;
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressed = key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl);
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isCtrlPressed = !(key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl));
        if (!_isCtrlPressed)
        {
            _straightBlockStartPoint = null;
            _auxiliaryPath.Clear();
        }
    }

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        if (_action is null)
        {
            return;
        }

        var position = e.Position;
        if (_startPoint is Point sp && _auxiliaryPath.Count > 2)
        {
            var highlightNodes = CanvasService.Current.HighlightNodes;
            var alreadyContained = highlightNodes.Contains(sp);

            var handleSize = SettingService.Current.CanvasSettings.NodeHandleSize;
            if (new Rect(
                    sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                highlightNodes.Add(sp);
                if (!alreadyContained)
                {
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
                }
            }
            else
            {
                highlightNodes.Clear();
                if (alreadyContained)
                {
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
                }
            }
        }

        if (!_isCtrlPressed && _isPointerPressed)
        {
            Draft(position);
        }

        if (_isCtrlPressed && _straightBlockStartPoint is Point point)
        {
            if (_auxiliaryPath.Count > 0 && _auxiliaryPath.LastOrDefault() != point)
            {
                _auxiliaryPath.RemoveAt(_auxiliaryPath.Count - 1);
            }
            _auxiliaryPath.Add(position);
            ChoreographyService.RequestRedrawCurrent();
        }
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressed = true;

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

        if (data.Vector is null)
        {
            return;
        }

        var pendingStraightBlock = _isCtrlPressed && _straightBlockStartPoint is not null;
        if (!pendingStraightBlock)
        {
            if (!IsInteriorMode)
            {
                _action = new BlockAction("Add block")
                {
                    DocumentId = (Guid)documentId,
                    LayerId = data.Vector.Id,
                    SymbolId = SymbolId,
                    SymbolSetId = SymbolSetId,
                };

                MarkId = null;
            }
            else
            {
                _action = new BlockAction("Edit block")
                {
                    DocumentId = (Guid)documentId,
                    MarkId = MarkId,
                };
            }

            _startPoint = position;

            if (_isCtrlPressed)
            {
                _straightBlockStartPoint = position;
            }

            if (IsInteriorMode)
            {
                var mark = MarkService.Current.Get((Guid)documentId, (ulong)MarkId!);
                if (mark is not BlockMarkModel model)
                {
                    throw new UnreachableException("THIS SHOULD NOT HAPPEN");
                }

                _interiorIndex = model.Data.GetBlockInteriorCount();
                _action.AppendInteriorPoint((ulong)_interiorIndex, position);
            }
            else
            {
                _action.AppendPoint(position);
            }
        }
        else
        {
            var handleSize = SettingService.Current.CanvasSettings.NodeHandleSize;
            if (_startPoint is Point sp &&
                new Rect(
                    sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                Apply();
            }
        }

        if (pendingStraightBlock)
        {
            Draft(position);
        }
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressed = false;

        if (_action is null)
        {
            return;
        }

        if (!_isCtrlPressed && _auxiliaryPath.Count > 2)
        {
            Apply();
        }

        Draft(e.Position);
    }

    public void SetMarks(Guid documentId, ulong[]? marks)
    {
        if (marks is null || marks.Length == 0)
        {
            MarkId = null;
            return;
        }

        // TODO: support multiple marks
        if (marks[0] is ulong id)
        {
            if (MarkId == id)
            {
                return;
            }

            var mark = MarkService.Current.Get(documentId, id);
            if (mark is BlockMarkModel)
            {
                _action = null;
                MarkId = id;

                return;
            }
        }

        MarkId = null;
    }

    private void Apply()
    {
        if (_action is null)
        {
            return;
        }

        ActionService.Current?.ExecuteCommand(_action);

        _action = null;
        _startPoint = null;

        _interiorIndex = null;

        if (_auxiliaryPath.Count > 0)
        {
            _auxiliaryPath.Clear();
        }
        if (CanvasService.Current.HighlightNodes.Count > 0)
        {
            CanvasService.Current.HighlightNodes.Clear();
        }

        ChoreographyService.MarkStaleBoundingBoxesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
        ChoreographyService.MarkStaleHighlightNodesCurrent();
    }

    private void Draft(Point position)
    {
        if (_action is null)
        {
            return;
        }

        if (IsInteriorMode)
        {
            _action.AppendInteriorPoint((ulong)_interiorIndex!, position);
        }
        else
        {
            _action.AppendPoint(position);
        }

        if (_isCtrlPressed)
        {
            _straightBlockStartPoint = position;
        }
        else
        {
            _straightBlockStartPoint = null;
        }

        _auxiliaryPath.Add(position);

        ChoreographyService.MarkDirtyCurrent();
    }
}