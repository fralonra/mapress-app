using System;
using System.Collections.Generic;
using Avalonia.Input;
using Mapress.Common;

namespace Mapress.Services;

public sealed class HotKeyService : NotifyPropChanged
{
    private readonly Dictionary<Type, Dictionary<(Key, KeyModifiers), KeyBinding>> _hotKeyMap = [];

    public static HotKeyService Current { get; } = new();

    private HotKeyService() { }

    public void HandleHotKey(Type type, Key key, KeyModifiers modifiers)
    {
        if (!_hotKeyMap.TryGetValue(type, out Dictionary<(Key, KeyModifiers), KeyBinding>? hotKeys))
        {
            return;
        }

        if (hotKeys.TryGetValue((key, modifiers), out var binding))
        {
            binding.Command.Execute(binding.CommandParameter);
        }
    }

    public void RegisterBindings(Type type, IEnumerable<KeyBinding> bindings)
    {
        if (!_hotKeyMap.TryGetValue(type, out Dictionary<(Key, KeyModifiers), KeyBinding>? hotKeys))
        {
            hotKeys = [];
            _hotKeyMap.Add(type, hotKeys);
        }

        foreach (var binding in bindings)
        {
            hotKeys[(binding.Gesture.Key, binding.Gesture.KeyModifiers)] = binding;
        }
    }

    public void UnSubscribe(Type type)
    {
        _hotKeyMap.Remove(type);
    }
}