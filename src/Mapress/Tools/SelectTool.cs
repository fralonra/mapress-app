using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed class SelectTool : IMapressTool
{
    public string Name => "Select";

    public string ToolTip => "Select and move objects";

    public bool IsActivated { get; set; }

    public MaterialIconKind Icon => MaterialIconKind.CursorDefault;

    public ToolKind Kind => ToolKind.Common;

    public void OnActivated(Vector position)
    {
        Serilog.Log.Information("SelectTool activated at {Position}", position);
    }

    public void OnKeyDown(Key key, KeyModifiers modifiers)
    {

    }

    public void OnMotion(Vector position)
    {
        Serilog.Log.Information("SelectTool motion at {Position}", position);
    }
}