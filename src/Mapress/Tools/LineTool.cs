using System;
using System.Linq;
using Avalonia;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;

namespace Mapress.Tools;

public sealed class LineTool : ToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Line";

    private LineAction? _action;

    private bool _isCtrlPressed;
    private bool _isPointerPressed;

    private bool _isPrependMode;

    private Point? _endPoint;
    private Point? _startPoint;
    private Point? _straightLineStartPoint;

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

    public LineTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.VectorLine,
        "Add line marker"
    )
    {
        DisplayLineSegments = true;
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

        _isPrependMode = false;

        _endPoint = null;
        _startPoint = null;
        _straightLineStartPoint = null;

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
            _straightLineStartPoint = null;
            CanvasService.Current.SetToolAuxiliaries(null);
        }
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (!_isPointerPressed)
        {
            if (MarkId is ulong markId)
            {
                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var mark = MarkService.Current.Get(documentId, markId)!;
                if (mark is not LineMarkModel line)
                {
                    return false;
                }

                var prevHighlightNode = line.HighlightNode;
                line.HighlightNode = null;

                var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
                if (_startPoint is Point sp &&
                    new Rect(
                        sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                        handleSize, handleSize
                    ).Contains(position))
                {
                    line.HighlightNode = 0;
                }
                else if (_endPoint is Point ep &&
                    new Rect(
                        ep.X - handleSize * 0.5, ep.Y - handleSize * 0.5,
                        handleSize, handleSize
                    ).Contains(position))
                {
                    line.HighlightNode = line.Path.Length - 1;
                }

                return prevHighlightNode != line.HighlightNode;
            }
        }
        else
        {
            if (!_isCtrlPressed)
            {
                return Apply(position);
            }

            if (_isCtrlPressed && _straightLineStartPoint is Point point)
            {
                var line = new AuxiliaryLine([point, position]);
                CanvasService.Current.SetToolAuxiliaries([line]);
                return true;
            }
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

        var pendingStraightLine = _isCtrlPressed && _straightLineStartPoint is not null;
        if (!pendingStraightLine)
        {
            var handleSize = SettingService.Current.AppSettings.NodeHandleSize;
            if (_startPoint is Point sp &&
                new Rect(
                    sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                _isPrependMode = true;

                if (_isCtrlPressed)
                {
                    _straightLineStartPoint = _startPoint;
                }
            }
            else if (_endPoint is Point ep &&
                new Rect(
                    ep.X - handleSize * 0.5, ep.Y - handleSize * 0.5,
                    handleSize, handleSize
                ).Contains(position))
            {
                _isPrependMode = false;

                if (_isCtrlPressed)
                {
                    _straightLineStartPoint = _endPoint;
                }
            }
            else
            {
                _action = new LineAction("Add line")
                {
                    DocumentId = (Guid)documentId,
                    LayerId = data.Vector.Id,
                    SymbolId = SymbolId,
                    SymbolSetId = SymbolSetId,
                };

                _isPrependMode = false;
                MarkId = null;

                if (_isCtrlPressed)
                {
                    _straightLineStartPoint = position;
                }

                if (_isPrependMode)
                {
                    _action?.PrependPoint(position);
                }
                else
                {
                    _action?.AppendPoint(position);
                }
            }

            _action ??= new LineAction("Edit line")
            {
                DocumentId = (Guid)documentId,
                MarkId = MarkId,
            };
        }

        if (pendingStraightLine)
        {
            return Apply(position);
        }

        return false;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _isPointerPressed = false;

        return false;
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
            if (mark is LineMarkModel model)
            {
                var path = model.Path;

                var startPoint = path.FirstOrDefault();
                if (startPoint is not null)
                {
                    _startPoint = new Point(startPoint.X, startPoint.Y);
                }

                var endPoint = path.LastOrDefault();
                if (endPoint is not null)
                {
                    _endPoint = new Point(endPoint.X, endPoint.Y);
                }

                if (_action?.MarkId != id)
                {
                    _action = null;
                }
                MarkId = id;

                return;
            }
        }

        MarkId = null;
    }

    private bool Apply(Point position)
    {
        var modified = false;
        if (_action is null)
        {
            return modified;
        }

        if (_isPrependMode)
        {
            modified = _action.PrependPoint(position);
        }
        else
        {
            modified = _action.AppendPoint(position);
        }

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(_action);

            MarkId ??= _action.MarkId;

            if (_isCtrlPressed)
            {
                _straightLineStartPoint = position;
            }
            else
            {
                _straightLineStartPoint = null;
            }


            if (_isPrependMode)
            {
                _startPoint = position;
                _endPoint ??= position;
            }
            else
            {
                _startPoint ??= position;
                _endPoint = position;
            }
        }

        return modified;
    }
}