using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace Mapress.Services;

public sealed class NavigationService<T>
{
    private readonly Dictionary<Type, object> _contexts = [];

    public static NavigationService<T> Current { get; } = new();

    public NavigationService()
    {
    }

    public void NavigateTo<I>(I id) where I : IConvertible
    {
        var context = GetContext<I>();
        var index = context?.Tabs
            .Select((tab, idx) => new { tab, idx })
            .FirstOrDefault(x => x.tab.Id.Equals(id))?.idx ?? -1;
        context?.CurrentIndex = index;
    }

    public NavigationContext<T, I>? GetContext<I>() where I : IConvertible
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

    public bool RegisterContext<I>(NavigationContext<T, I> context) where I : IConvertible
    {
        return _contexts.TryAdd(typeof(I), context);
    }
}

public class NavigationContext<T, I>(IEnumerable<NavigationTab<T, I>> tabs) where I : IConvertible
{
    protected int _currentIndex = -1;

    public ObservableCollection<NavigationTab<T, I>> Tabs { get; } = new ObservableCollection<NavigationTab<T, I>>(tabs);

    public int CurrentIndex
    {
        get => _currentIndex;
        set
        {
            if (_currentIndex != value)
            {
                _currentIndex = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentIndex)));
            }
        }
    }
    public NavigationTab<T, I>? CurrentTab => Tabs.ElementAtOrDefault(_currentIndex);

    public event PropertyChangedEventHandler? PropChanged;
}

public class NavigationTab<T, I>(I id, string header, T content) where I : IConvertible
{
    public I Id { get; } = id;
    public string Header { get; } = header;
    public T Content { get; } = content;
}