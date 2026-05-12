using System;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ReactiveUI;

namespace Mapress.Tools;

public sealed partial class ZoomTool : ReactiveObject, IMapressTool
{
    public string Name => "Zoom";

    public string ToolTip => "Zoom in and out";

    public bool IsActivated { get; set; }

    public Bitmap Icon { get; }

    public ToolKind Kind => ToolKind.Common;

    public ZoomTool()
    {
        var uri = new Uri("avares://Mapress/Assets/Tools/zoom.png");
        Icon = new Bitmap(AssetLoader.Open(uri));
    }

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