using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed class ZoomTool : IMapressTool
{
    public string Name => "Zoom";

    public string ToolTip => "Zoom in and out";

    public bool IsActivated { get; set; }

    public MaterialIconKind Icon => MaterialIconKind.Magnify;

    public ToolKind Kind => ToolKind.Common;

    public void OnActivated(Vector position)
    {
        Serilog.Log.Information("ZoomTool activated at {Position}", position);
    }

    public void OnKeyDown(Key key, KeyModifiers modifiers)
    {

    }

    public void OnMotion(Vector position)
    {
        Serilog.Log.Information("ZoomTool motion at {Position}", position);
    }
}