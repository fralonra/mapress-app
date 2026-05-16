using Avalonia;
using Avalonia.Input;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public enum ZoomMode
{
    In,
    Out
}

public sealed partial class ZoomTool : ToolBase
{
    public new string IconKey
    {
        get
        {
            var key = Mode == ZoomMode.In ? "In" : "Out";
            return Name + key;
        }
    }

    [Reactive] private ZoomMode _mode = ZoomMode.In;

    public ZoomTool() : base(
        "Zoom",
        ToolKind.Common,
        MaterialIconKind.MagnifyPlusOutline,
        "Zoom in and out"
    )
    {
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            ChangeMode(data.Canvas);
        }
    }

    public override void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data)
    {
        if (key.Equals(Key.LeftCtrl) || key.Equals(Key.RightCtrl))
        {
            ChangeMode(data.Canvas);
        }
    }

    public override void OnPointerDown(Point position, ToolData data)
    {
        if (Mode == ZoomMode.In)
        {
            CanvasService.Current.Zoom(data.Canvas, SettingService.Current.Settings.ZoomStep);
        }
        else
        {
            CanvasService.Current.Zoom(data.Canvas, -SettingService.Current.Settings.ZoomStep);
        }
    }

    private void ChangeMode(CanvasModel canvas)
    {
        if (Mode == ZoomMode.In)
        {
            Mode = ZoomMode.Out;
            Icon = MaterialIconKind.MagnifyMinusOutline;
        }
        else
        {
            Mode = ZoomMode.In;
            Icon = MaterialIconKind.MagnifyPlusOutline;
        }

        canvas.Cursor = CursorService.Current.GetOrCreate(IconKey, Icon, 24, PixelPoint.Origin);
    }
}