using System;
using Avalonia;
using Avalonia.Input;
using Mapress.Common;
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

public sealed partial class ZoomTool : ToolWithChangingCursorBase
{
    public const string ToolKey = "Zoom";

    public override string CursorKey
    {
        get
        {
            return Name + Mode.ToString();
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
        CursorNeedReticle = false;
        CursorOffset = PixelPoint.Origin;

        this.WhenAnyValue(x => x.Mode)
            .Subscribe(_ =>
            {
                if (Mode == ZoomMode.In)
                {
                    Cursor = MaterialIconKind.MagnifyPlusOutline;
                }
                else
                {
                    Cursor = MaterialIconKind.MagnifyMinusOutline;
                }
            });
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

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        if (data.Canvas is null)
        {
            return;
        }

        if (Mode == ZoomMode.In)
        {
            CanvasService.Zoom(data.Canvas, SettingService.Current.AppSettings.ZoomStep);
        }
        else
        {
            CanvasService.Zoom(data.Canvas, -SettingService.Current.AppSettings.ZoomStep);
        }
        // TODO
        // CanvasService.TranslateTo(data.Canvas, Vector.Zero);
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