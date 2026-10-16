using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Common;

namespace Mapress.Services;

public sealed class HotKeyService : NotifyPropChanged
{
    private readonly Dictionary<Type, List<KeyBinding>> _hotKeyMap = [];
    private readonly Dictionary<Type, Window> _windowMap = [];

    public static HotKeyService Current { get; } = new();

    private HotKeyService() { }

    public void RegisterBindings(Type type, IEnumerable<KeyBinding> bindings)
    {
        if (!_hotKeyMap.ContainsKey(type))
        {
            _hotKeyMap.Add(type, []);
        }

        _hotKeyMap[type].AddRange(bindings);

        LoadBindings(type);
    }

    public void Subscribe(Window window)
    {
        var type = window.GetType();
        if (_windowMap.ContainsKey(type))
        {
            return;
        }

        _windowMap.Add(type, window);

        LoadBindings(type);
    }

    public void UnSubscribe(Type type)
    {
        _hotKeyMap.Remove(type);
        _windowMap.Remove(type);
    }

    private void LoadBindings(Type type)
    {
        if (!_windowMap.ContainsKey(type) || !_hotKeyMap.ContainsKey(type))
        {
            return;
        }

        var window = _windowMap[type];
        window.KeyBindings.Clear();
        foreach (var binding in _hotKeyMap[type])
        {
            window.KeyBindings.Add(binding);
        }
    }
}