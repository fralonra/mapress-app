using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed partial class ZoomTool : ToolBase
{
    public ZoomTool() : base(
        "Zoom",
        ToolKind.Common,
        MaterialIconKind.Magnify,
        "Zoom in and out"
    )
    {
    }

    public override void OnActivated(Vector position)
    {
        Serilog.Log.Information("ZoomTool activated at {Position}", position);
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers)
    {
    }

    public override void OnMotion(Vector position)
    {
        Serilog.Log.Information("ZoomTool motion at {Position}", position);
    }
}