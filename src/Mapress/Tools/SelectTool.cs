using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed class SelectTool : ToolBase
{
    public SelectTool() : base(
        "Select",
        ToolKind.Vector,
        RequestedData.None,
        MaterialIconKind.CursorDefault,
        "Select and move objects"
    )
    {
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data)
    {
    }

    public override void OnMotion(Point position, ToolData data)
    {
        Serilog.Log.Information("SelectTool motion at {Position}", position);
    }
}