using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Mapress.Services;

public sealed class NavigationService<T>()
{
    private readonly Dictionary<Type, object> _contexts = [];

    public static NavigationService<T> Current { get; } = new();

    public void NavigateTo<I>(I id)
    {
        var context = GetContext<I>();
        var tab = context?.Tabs
            .FirstOrDefault(x => x.Id?.Equals(id) ?? false);

        context?.CurrentTab = tab;
    }

    public NavigationContext<T, I>? GetContext<I>()
    {
        var obj = _contexts.GetValueOrDefault(typeof(I));

        if (obj is NavigationContext<T, I> context)
        {
            return context;
        }
        else
        {
            return null;
        }
    }

    public bool RegisterContext<I>(NavigationContext<T, I> context)
    {
        return _contexts.TryAdd(typeof(I), context);
    }
}

public class NavigationContext<T, I>(IEnumerable<NavigationTab<T, I>> tabs)
{
    public ObservableCollection<NavigationTab<T, I>> Tabs { get; } = new ObservableCollection<NavigationTab<T, I>>(tabs);

    public NavigationTab<T, I>? CurrentTab
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentTab)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;
}

public class NavigationTab<T, I>(I id, string header, T content)
{
    public I Id { get; } = id;
    public string Header { get; } = header;
    public T Content { get; } = content;
}