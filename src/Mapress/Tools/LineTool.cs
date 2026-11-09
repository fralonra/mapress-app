using System;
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

namespace Mapress.Tools;

public sealed class LineTool : SymbolToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Line";

    private IDisposable? _documentPipeline;
    private IDisposable? _selectedMarksPipeline;

    private LineAction? _action;

    private bool _isCtrlPressed;
    private bool _isPointerPressed;

    private bool _isPrependMode;

    private Point? _endPoint;
    private Point? _startPoint;
    private Point? _straightLineStartPoint;

    public ulong? MarkId;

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

    public override void OnMotion(PaperPointerEventArgs e, ToolData data)
    {
        var position = e.Position;
        if (MarkId is ulong markId)
        {
            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            var mark = MarkService.Current.Get(documentId, markId)!;
            if (mark is LineMarkModel line)
            {
                var prevHighlightNode = line.HighlightNode;
                line.HighlightNode = null;

                var handleSize = SettingService.Current.CanvasSettings.NodeHandleSize;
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

                if (prevHighlightNode != line.HighlightNode)
                {
                    ChoreographyService.MarkStaleHighlightNodesCurrent();
                }
            }
        }

        if (!_isPointerPressed)
        {
            if (_isCtrlPressed && _straightLineStartPoint is Point point)
            {
                var line = new AuxiliaryLine([point, position]);
                CanvasService.Current.SetToolAuxiliaries([line]);
            }
        }
        else if (!_isCtrlPressed)
        {
            Apply(position);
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

        var pendingStraightLine = _isCtrlPressed && _straightLineStartPoint is not null;
        if (!pendingStraightLine)
        {
            var handleSize = SettingService.Current.CanvasSettings.NodeHandleSize;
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
            Apply(position);
        }
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressed = false;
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

    private void Apply(Point position)
    {
        if (_action is null)
        {
            return;
        }

        if (_isPrependMode)
        {
            _action.PrependPoint(position);
        }
        else
        {
            _action.AppendPoint(position);
        }

        ActionService.Current?.ExecuteCommand(_action);
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
        ChoreographyService.MarkStaleHighlightNodesCurrent();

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
}