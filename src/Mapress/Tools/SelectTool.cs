using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed class SelectTool : ToolBase
{
    public SelectTool() : base(
        "Select",
        ToolKind.Common,
        MaterialIconKind.CursorDefault,
        "Select and move objects"
    )
    {
    }

    public override void OnActivated(Vector position)
    {
        Serilog.Log.Information("SelectTool activated at {Position}", position);
    }

    public override void OnKeyDown(Key key, KeyModifiers modifiers)
    {
    }

    public override void OnMotion(Vector position)
    {
        Serilog.Log.Information("SelectTool motion at {Position}", position);
    }
}