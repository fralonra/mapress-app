using Avalonia;
using Avalonia.Input;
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
    private bool _ctrlPressed = false;

    [Reactive] private ZoomMode _mode = ZoomMode.In;

    public ZoomTool() : base(
        "Zoom",
        ToolKind.Common,
        MaterialIconKind.Magnify,
        "Zoom in and out"
    )
    {
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers)
    {
        if ((!_ctrlPressed && modifiers.HasFlag(KeyModifiers.Control))
            || (_ctrlPressed && !modifiers.HasFlag(KeyModifiers.Control)))
        {
            ChangeMode();
            _ctrlPressed = !_ctrlPressed;
        }
    }

    public override void OnPointerDown(Vector position)
    {
        if (Mode == ZoomMode.In)
        {

        }
        else
        {

        }
    }

    private void ChangeMode()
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