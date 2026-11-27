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

namespace Mapress.Tools;

public sealed class LineTool : SymbolToolBase, IToolWithMarkNotify
{
    public const string ToolKey = "Line";

    public override string DetailedTip => $"{ToolTip}. Press (Enter) to confirm. Press (Esc) to cancel.";

    private IDisposable? _documentPipeline;
    private IDisposable? _selectedMarksPipeline;

    private LineAction? _action;

    private bool _isPointerPressing;

    private bool _isEditMode;
    private bool _isPrependMode;

    private Point? _endPoint;
    private Point? _startPoint;

    private readonly ObservableCollection<Point> _draftPath = [];

    public ulong? MarkId { get; private set; }

    public LineTool() : base(
        ToolKey,
        ToolKind.Vector,
        RequestedData.Vector,
        MaterialIconKind.VectorLine,
        "Add line marker"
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

        _isEditMode = false;
        _isPrependMode = false;

        _endPoint = null;
        _startPoint = null;

        _draftPath.Clear();

        MarkId = null;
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
        var position = e.Position;
        if (MarkId is ulong markId)
        {
            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            var mark = MarkService.Current.Get(documentId, markId)!;
            if (mark is LineMarkModel line)
            {
                var prevHighlightNode = line.HighlightNode;
                line.HighlightNode = null;

                var handleSize = SettingService.Current.Settings.NodeHandleSize;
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

        if (_action is null)
        {
            return;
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

        var handleSize = SettingService.Current.Settings.NodeHandleSize;
        if (_startPoint is Point sp &&
            new Rect(
                sp.X - handleSize * 0.5, sp.Y - handleSize * 0.5,
                handleSize, handleSize
            ).Contains(position))
        {
            _isEditMode = true;
            _isPrependMode = true;
        }
        else if (_endPoint is Point ep &&
            new Rect(
                ep.X - handleSize * 0.5, ep.Y - handleSize * 0.5,
                handleSize, handleSize
            ).Contains(position))
        {
            _isEditMode = true;
            _isPrependMode = false;
        }
        else
        {
            _isEditMode = false;
            _isPrependMode = false;
            MarkId = null;
        }

        if (_isEditMode)
        {
            _action = new LineAction("Edit line")
            {
                DocumentId = documentId,
                MarkId = MarkId,
            };
        }
        else
        {
            _action = new LineAction("Add line")
            {
                DocumentId = documentId,
                LayerId = data.Vector.Id,
                SymbolId = SymbolId,
                SymbolSetId = SymbolSetId,
            };
        }

        Draft(position);
        _draftPath.Add(position);
    }

    public override void OnPointerUp(PaperPointerEventArgs e, ToolData data)
    {
        _isPointerPressing = false;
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
        _isEditMode = false;
        _isPrependMode = false;
        _draftPath.Clear();
    }

    private void Draft(Point position)
    {
        if (_action is null)
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        _draftPath.Add(position);

        if (_isPrependMode)
        {
            _action.PrependPoint(position);
        }
        else
        {
            _action.AppendPoint(position);
        }
    }
}