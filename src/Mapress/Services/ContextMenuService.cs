using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Mapress.Common;

namespace Mapress.Services;

public class ContextMenuKey
{
    public static ContextMenuKey OnCanvas => new("ContextMenuOnCanvas");

    public static readonly ReadOnlyCollection<ContextMenuKey> AllKeys = [
        OnCanvas,
    ];

    public string Key { get; }

    private ContextMenuKey(string key)
    {
        Key = key;
    }

    public override string ToString() => Key;
}

public sealed class ContextMenuService : NotifyPropChanged
{
    private readonly Dictionary<string, ContextMenu> _menus = [];

    public bool TargetOnMark
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }

    public static ContextMenuService Current { get; } = new();

    private ContextMenuService()
    {
    }

    public void Open(ContextMenuKey key)
    {
        if (!_menus.TryGetValue(key.ToString(), out var menu))
        {
            Serilog.Log.Warning($"Failed to open context menu. Item with id {key} not found");
            return;
        }

        var parent = LifetimeService.Current.MainWindow!;
        menu.Open(parent);

        return;
    }

    public ulong? OpenWithMarkCheck(ContextMenuKey key, Point position)
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return null;
        }

        var id = HitTestService.HitTestMark(documentId, position);
        TargetOnMark = id is ulong;

        Open(key);
        return id;
    }

    public void Register(ContextMenuKey key, ContextMenu contextMenu)
    {
        _menus.TryAdd(key.ToString(), contextMenu);
    }
}