using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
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

    public override string DetailedTip => $"{ToolTip}. Press (ENTER) to confirm. Press (ESC) to cancel. Press (CTRL) to switch interior mode.";

    private IDisposable? _documentPipeline;
    private IDisposable? _selectedMarksPipeline;

    private BlockAction? _action;

    private bool _isPointerPressing;

    private ulong? _interiorIndex;
    private Point? _startPoint;

    private readonly ObservableCollection<Point> _draftPath = [];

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

        _draftPath
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                if (value.Count < 1)
                {
                    CanvasService.Current.SetToolAuxiliaries(null);
                }
                else
                {
                    var line = new AuxiliaryLine([.. value]);
                    CanvasService.Current.SetToolAuxiliaries([line]);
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

        _isPointerPressing = false;

        _interiorIndex = null;
        _startPoint = null;
        MarkId = null;
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            IsInteriorMode = !IsInteriorMode;
        }
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.Enter))
        {
            Apply();
        }
        else if (key.Equals(Key.Escape))
        {
            Discard();
        }
    }

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        if (_action is null)
        {
            return;
        }

        var position = e.Position;
        if (_startPoint is Point sp && _draftPath.Count > 2)
        {
            var highlightNodes = CanvasService.Current.HighlightNodes;
            var alreadyContained = highlightNodes.Contains(sp);

            var handleSize = SettingService.Current.Settings.NodeHandleSize;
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

        if (_isPointerPressing)
        {
            Draft(position);
        }
        else
        {
            _draftPath[^1] = position;
        }
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressing = true;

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

        if (_action is not null)
        {
            Draft(position);
            return;
        }

        if (IsInteriorMode)
        {
            _action = new BlockAction("Edit block")
            {
                DocumentId = documentId,
                MarkId = MarkId,
            };

            var mark = MarkService.Current.Get(documentId, (ulong)MarkId!);
            if (mark is not BlockMarkModel model)
            {
                throw new UnreachableException("THIS SHOULD NOT HAPPEN");
            }

            _interiorIndex = model.Data.GetBlockInteriorCount();
        }
        else
        {
            _action = new BlockAction("Add block")
            {
                DocumentId = documentId,
                LayerId = data.Vector.Id,
                SymbolId = SymbolId,
                SymbolSetId = SymbolSetId,
            };

            MarkId = null;
        }

        _startPoint = position;

        Draft(position);
        _draftPath.Add(position);
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressing = false;

        var handleSize = SettingService.Current.Settings.NodeHandleSize;
        if (_startPoint is Point sp &&
            _draftPath.Count > 2 &&
            new Rect(
                sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                handleSize, handleSize
            ).Contains(e.Position))
        {
            Apply();
        }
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
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        ActionService.Current?.ExecuteCommand(_action);

        CanvasService.Current.HighlightNodes.Clear();
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
        ChoreographyService.MarkStaleHighlightNodesCurrent();

        MarkId = null;
        SetMarks(documentId, [(ulong)_action.MarkId!]);

        Discard();
    }

    private void Discard()
    {
        _action = null;
        _interiorIndex = null;
        _startPoint = null;
        _draftPath.Clear();
    }

    private void Draft(Point position)
    {
        if (_action is null)
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        _draftPath.Add(position);

        if (IsInteriorMode)
        {
            _action.AppendInteriorPoint((ulong)_interiorIndex!, position);
        }
        else
        {
            _action.AppendPoint(position);
        }
    }
}