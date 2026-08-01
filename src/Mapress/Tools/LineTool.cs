using System;
using Avalonia;
using Avalonia.Input;
using Mapress.Actions;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;

namespace Mapress.Tools;

public sealed class LineTool : ToolBase
{
    public const string ToolKey = "Line";

    private LineAction? _action;

    private bool _isPressed;
    private bool _isStraightMode;
    private Point? _lastPoint;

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
    }

    public override void OnDeactivated()
    {
        _action = null;
        _lastPoint = null;
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        _isStraightMode = key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl);
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (_isStraightMode && (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl)))
        {
            _isStraightMode = false;

            CanvasService.Current.SetToolAuxiliaries(null);
        }
    }

    public override bool OnMotion(Point position, ToolData data)
    {
        if (_action is null)
        {
            return false;
        }

        if (!_isStraightMode && _isPressed)
        {
            return Apply(position);
        }

        if (_isStraightMode && _lastPoint is Point lastPoint)
        {
            var line = new AuxiliaryLine([lastPoint, position]);
            CanvasService.Current.SetToolAuxiliaries([line]);
            return true;
        }

        return false;
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _isPressed = true;

        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return false;
        }

        if (data.Vector is null)
        {
            return false;
        }

        if (_isStraightMode && _lastPoint is Point lastPoint && _action is not null)
        {
            var line = new AuxiliaryLine([lastPoint, position]);
            CanvasService.Current.SetToolAuxiliaries([line]);
            return true;
        }

        _action = new LineAction("Add line")
        {
            DocumentId = (Guid)documentId,
            LayerId = data.Vector.Id,
            LayerUId = (Guid)workspace.CurrentLayerId!,
            SymbolId = SymbolId,
            SymbolSetId = SymbolSetId,
        };
        _action.AddPoint(position);

        _lastPoint = position;

        return false;
    }

    public override bool OnPointerUp(Point position, ToolData data)
    {
        _isPressed = false;

        if (_action is null)
        {
            return false;
        }

        _lastPoint = position;
        var redrawn = Apply(position);

        if (!_isStraightMode)
        {
            _action = null;
        }

        return redrawn;
    }

    private bool Apply(Point position)
    {
        var modified = false;
        if (_action is null)
        {
            return modified;
        }

        modified = _action.AddPoint(position);

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(_action);
        }

        return modified;
    }
}