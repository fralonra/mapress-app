using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class BrushService
{
    private readonly List<BrushViewModel> _list = [];
    public ReadOnlyCollection<BrushViewModel> List;

    public static BrushService Current { get; } = new();

    private BrushService()
    {
        List = new(_list);
    }

    public void Register(Brush.Brush data)
    {
        _list.Add(new BrushViewModel(data));
    }

    public static void LoadBuiltinResources()
    {
        Current.Register(new Brush.Brush()
        {
            Name = "hardness005",
            Hardness = 0.05,
        });
        Current.Register(new Brush.Brush()
        {
            Name = "hardness025",
            Hardness = 0.25,
        });
        Current.Register(new Brush.Brush()
        {
            Name = "hardness050",
            Hardness = 0.5,
        });
        Current.Register(new Brush.Brush()
        {
            Name = "hardness075",
            Hardness = 0.75,
        });
        Current.Register(new Brush.Brush()
        {
            Name = "hardness100",
        });
        Current.Register(new Brush.Brush()
        {
            Name = "border_radius0",
            BorderRadius = 0,
        });
        Current.Register(new Brush.Brush()
        {
            Name = "border_radius025",
            BorderRadius = 0.25,
        });
    }

    public static void LoadExternalResources()
    {
        foreach (string file in Directory.EnumerateFiles(SettingService.BrushesFolder, "*.yaml"))
        {
            var brush = Brush.Reader.Read(file);
            if (brush is null)
            {
                continue;
            }

            Current.Register(brush);
        }
    }
}