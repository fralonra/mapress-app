using System;
using Avalonia;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI;

namespace Mapress.Tools;

public abstract class ToolWithChangingCursorBase : ToolBase
{
    private CanvasModel? _canvas;
    private bool _pendingCursor = false;

    public ToolWithChangingCursorBase(
        string name,
        ToolKind kind,
        RequestedData dataFlags,
        MaterialIconKind icon,
        string toolTip
    ) : base(
        name, kind, dataFlags, icon, toolTip
    )
    {
        this.WhenAnyValue(x => x.Cursor)
            .Subscribe(_ => SetCursor());
    }

    public override void OnPointerEnter(Point position, ToolData data)
    {
        _canvas = data.Canvas;
        if (_pendingCursor)
        {
            SetCursor();
        }
    }

    protected void SetCursor()
    {
        if (_canvas is null)
        {
            _pendingCursor = true;
            return;
        }

        _canvas.Cursor = CursorService.Current.GetOrCreate(
            CursorKey, Cursor, CursorSize, CursorNeedReticle, CursorOffset
        );
        _pendingCursor = false;
    }
}