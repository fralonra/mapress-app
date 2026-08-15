using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Mapress.Tools;

public sealed class BlockTool : ToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Block";

    private BlockAction? _action;

    private bool _isCtrlPressed;
    private bool _isPointerPressed;
    private bool _isShiftPressed;

    // private bool _isPrependMode;

    // private Point? _endPoint;
    private Point? _startPoint;
    private Point? _straightBlockStartPoint;

    private readonly ObservableCollection<Point> _auxiliaryPath = [];

    public ulong? MarkId;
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

    public BlockTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.VectorSquare,
        "Add block marker"
    )
    {
        DisplayLineSegments = true;

        _auxiliaryPath
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                AuxiliaryRectSolid? startRect = null;
                if (_startPoint is Point position)
                {
                    var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
                    startRect = new AuxiliaryRectSolid(new(
                        position.X - handleSize * 0.5,
                        position.Y - handleSize * 0.5,
                        handleSize, handleSize
                    ));
                }

                if (value.Count < 2)
                {
                    CanvasService.Current.SetToolAuxiliaries(startRect is null ? null : [startRect]);
                }
                else
                {
                    var line = new AuxiliaryLine([.. value]);
                    CanvasService.Current.SetToolAuxiliaries(startRect is null ? [line] : [line, startRect]);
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

        // _endPoint = null;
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

        if (!_isCtrlPressed && _isPointerPressed)
        {
            return Draft(position);
        }

        if (_isCtrlPressed && _straightBlockStartPoint is Point point)
        {
            if (_auxiliaryPath.LastOrDefault() != point)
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
            // var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
            // if (_startPoint is Point sp &&
            //     new Rect(
            //         sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
            //         handleSize, handleSize
            //     ).Contains(position))
            // {
            //     _isPrependMode = true;

            //     if (_isCtrlPressed)
            //     {
            //         _straightBlockStartPoint = _startPoint;
            //     }
            // }
            // else if (_endPoint is Point ep &&
            //     new Rect(
            //         ep.X - handleSize * 0.5, ep.Y - handleSize * 0.5,
            //         handleSize, handleSize
            //     ).Contains(position))
            // {
            //     _isPrependMode = false;

            //     if (_isCtrlPressed)
            //     {
            //         _straightBlockStartPoint = _endPoint;
            //     }
            // }
            // else
            // {
            _action = new BlockAction("Add block")
            {
                DocumentId = (Guid)documentId,
                LayerId = data.Vector.Id,
                SymbolId = SymbolId,
                SymbolSetId = SymbolSetId,
            };

            // _isPrependMode = false;
            _startPoint = position;
            MarkId = null;

            if (_isCtrlPressed)
            {
                _straightBlockStartPoint = position;
            }

            _action.AppendPoint(position);

            // if (_isPrependMode)
            // {
            //     _action?.PrependPoint(position);
            // }
            // else
            // {
            //     _action?.AppendPoint(position);
            // }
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

        _action ??= new BlockAction("Edit block")
        {
            DocumentId = (Guid)documentId,
            MarkId = MarkId,
        };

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
            if (mark is BlockMarkModel model)
            {
                // var path = model.Path;

                // var startPoint = path.FirstOrDefault();
                // if (startPoint is not null)
                // {
                //     _startPoint = new Point(startPoint.X, startPoint.Y);
                // }

                // var endPoint = path.LastOrDefault();
                // if (endPoint is not null)
                // {
                //     _endPoint = new Point(endPoint.X, endPoint.Y);
                // }

                // if (_action?.MarkId != id)
                // {
                //     _action = null;
                // }
                // MarkId = id;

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

        _auxiliaryPath.Clear();

        return true;
    }

    private void Cancel()
    {

    }

    private bool Draft(Point position)
    {
        var modified = false;
        if (_action is null)
        {
            return modified;
        }

        modified = _action.AppendPoint(position);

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

    // private bool DraftInterior(Point position)
    // {
    //     var modified = false;
    //     if (_action is null)
    //     {
    //         return modified;
    //     }

    //     modified = _action.AppendPoint(position);

    //     if (modified)
    //     {
    //         if (_isCtrlPressed)
    //         {
    //             _straightBlockStartPoint = position;
    //         }
    //         else
    //         {
    //             _straightBlockStartPoint = null;
    //         }

    //         _auxiliaryPath.Add(position);
    //     }

    //     return modified;
    // }
}