using System;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ReactiveUI;

namespace Mapress.Tools;

public sealed class SelectTool : ReactiveObject, IMapressTool
{
    public string Name => "Select";

    public string ToolTip => "Select and move objects";

    public bool IsActivated { get; set; }

    public Bitmap Icon { get; }

    public ToolKind Kind => ToolKind.Common;

    public SelectTool()
    {
        var uri = new Uri("avares://Mapress/Assets/Tools/select.png");
        Icon = new Bitmap(AssetLoader.Open(uri));
    }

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