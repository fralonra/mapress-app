using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls;

namespace Mapress.Services;

public class ContextMenuKey
{
    public static ContextMenuKey OnCanvas => new("ContextMenuOnCanvas");
    public static ContextMenuKey OnMark => new("ContextMenuOnMark");
    public static ContextMenuKey ToPaste => new("ContextMenuToPaste");

    public static readonly ReadOnlyCollection<ContextMenuKey> AllKeys = [
        OnCanvas,
        OnMark,
        ToPaste
    ];

    public string Key { get; }

    private ContextMenuKey(string key)
    {
        Key = key;
    }

    public override string ToString() => Key;
}

public sealed class ContextMenuService
{
    private readonly Dictionary<string, ContextMenu> _menus = [];

    public static ContextMenuService Current { get; } = new();

    private ContextMenuService()
    {
    }

    public void Open(ContextMenuKey key)
    {
        if (!_menus.TryGetValue(key.ToString(), out ContextMenu? menu))
        {
            Serilog.Log.Warning($"Failed to open context menu. Item with id {key} not found");
            return;
        }

        var parent = LifetimeService.Current.MainWindow!;
        menu.Open(parent);
    }

    public void Register(ContextMenuKey key, ContextMenu contextMenu)
    {
        _menus.TryAdd(key.ToString(), contextMenu);
    }
}