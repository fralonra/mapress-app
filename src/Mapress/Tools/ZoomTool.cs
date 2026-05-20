using System;
using Avalonia;
using Avalonia.Input;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public enum ZoomMode
{
    In,
    Out
}

public sealed partial class ZoomTool : ToolBase
{
    public static string ToolKey = "Zoom";

    private CanvasModel? _canvas;
    private bool _pendingIcon = false;

    public override string IconKey
    {
        get
        {
            var key = Mode == ZoomMode.In ? "In" : "Out";
            return Name + key;
        }
    }

    [Reactive] private ZoomMode _mode = ZoomMode.In;

    public ZoomTool() : base(
        ToolKey,
        ToolKind.All,
        RequestedData.Canvas,
        MaterialIconKind.MagnifyPlusOutline,
        "Zoom in and out"
    )
    {
        this.WhenAnyValue(x => x.Mode)
            .Subscribe(value =>
            {
                if (Mode == ZoomMode.In)
                {
                    Icon = MaterialIconKind.MagnifyPlusOutline;
                }
                else
                {
                    Icon = MaterialIconKind.MagnifyMinusOutline;
                }

                SetCursor();
            });
        this.WhenAnyValue(x => x.Icon)
            .Subscribe(value => SetCursor());
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            SwitchMode();
        }
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            SwitchMode();
        }
    }

    public override void OnPointerDown(Point position, ToolData data)
    {
        if (data.Canvas is null)
        {
            return;
        }

        if (Mode == ZoomMode.In)
        {
            CanvasService.Current.Zoom(data.Canvas, SettingService.Current.Settings.ZoomStep);
        }
        else
        {
            CanvasService.Current.Zoom(data.Canvas, -SettingService.Current.Settings.ZoomStep);
        }
    }

    public override void OnPointerEnter(Point position, ToolData data)
    {
        _canvas = data.Canvas;
        if (_pendingIcon)
        {
            _canvas?.Cursor = CursorService.Current.GetOrCreate(IconKey, Icon, 24, PixelPoint.Origin);
        }
    }

    private void SetCursor()
    {
        if (_canvas is null)
        {
            _pendingIcon = true;
            return;
        }

        _canvas.Cursor = CursorService.Current.GetOrCreate(IconKey, Icon, 24, PixelPoint.Origin);
    }

    private void SwitchMode()
    {
        if (Mode == ZoomMode.In)
        {
            Mode = ZoomMode.Out;
        }
        else
        {
            Mode = ZoomMode.In;
        }
    }
}