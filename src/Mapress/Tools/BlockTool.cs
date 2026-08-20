using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Input;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BlockTool : ToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Block";

    private BlockAction? _action;

    private bool _isCtrlPressed;
    private bool _isPointerPressed;

    private Point? _startPoint;
    private Point? _straightBlockStartPoint;

    private ulong? _interiorIndex;

    private readonly ObservableCollection<Point> _auxiliaryPath = [];

    public ulong? SymbolId;
    public Guid? SymbolSetId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                SymbolId = null;
            }
        }
    }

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
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get((Guid)documentId)!.SelectedMarks;
        SetMarks((Guid)documentId, [.. selectedMarks]);
    }

    public override void OnDeactivated()
    {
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

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_action is null)
        {
            return false;
        }

        if (_startPoint is Point sp && _auxiliaryPath.Count > 2)
        {
            var highlightNodes = CanvasService.Current.HighlightNodes;
            var alreadyContained = highlightNodes.Contains(sp);

            var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
            if (new Rect(
                    sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                highlightNodes.Add(sp);
                if (!alreadyContained)
                {
                    CanvasService.Current.RequestRedraw();
                }
            }
            else
            {
                highlightNodes.Clear();
                if (alreadyContained)
                {
                    CanvasService.Current.RequestRedraw();
                }
            }
        }

        if (!_isCtrlPressed && _isPointerPressed)
        {
            return Draft(position);
        }

        if (_isCtrlPressed && _straightBlockStartPoint is Point point)
        {
            if (_auxiliaryPath.Count > 0 && _auxiliaryPath.LastOrDefault() != point)
            {
                _auxiliaryPath.RemoveAt(_auxiliaryPath.Count - 1);
            }
            _auxiliaryPath.Add(position);
            return true;
        }

        return false;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _isPointerPressed = true;

        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return false;
        }

        if (data.Vector is null)
        {
            return false;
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
            var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
            if (_startPoint is Point sp &&
                new Rect(
                    sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                return Apply();
            }
        }

        if (pendingStraightBlock)
        {
            return Draft(position);
        }

        return false;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _isPointerPressed = false;

        if (_action is null)
        {
            return false;
        }

        if (!_isCtrlPressed && _auxiliaryPath.Count > 2)
        {
            return Apply();
        }

        return Draft(position);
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

    private bool Apply()
    {
        if (_action is null || ActionService.Current is not ActionService service)
        {
            return false;
        }

        service.ExecuteCommand(_action);

        _action = null;
        _startPoint = null;

        _interiorIndex = null;

        _auxiliaryPath.Clear();
        CanvasService.Current.HighlightNodes.Clear();

        return true;
    }

    private bool Draft(Point position)
    {
        var modified = false;
        if (_action is null)
        {
            return modified;
        }

        if (IsInteriorMode)
        {
            modified = _action.AppendInteriorPoint((ulong)_interiorIndex!, position);
        }
        else
        {
            modified = _action.AppendPoint(position);
        }

        if (modified)
        {
            if (_isCtrlPressed)
            {
                _straightBlockStartPoint = position;
            }
            else
            {
                _straightBlockStartPoint = null;
            }

            _auxiliaryPath.Add(position);
        }

        return modified;
    }
}