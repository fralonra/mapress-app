using System;
using System.Collections.Generic;

public abstract class StoreServiceBase<T>
{
    protected readonly Dictionary<Guid, T> _store = [];

    public T? Get(Guid id)
    {
        if (!_store.ContainsKey(id))
        {
            Serilog.Log.Warning($"Get: {typeof(T)} {id} not found");
            return default;
        }
        return _store.GetValueOrDefault(id);
    }

    public Guid Register(T data)
    {
        var id = Guid.NewGuid();
        while (_store.ContainsKey(id))
        {
            id = Guid.NewGuid();
        }
        _store.Add(id, data);
        Serilog.Log.Information($"Register: {typeof(T)} {id}");

        return id;
    }

    public void Remove(Guid id)
    {
        if (!_store.Remove(id))
        {
            Serilog.Log.Warning($"Remove: {typeof(T)} {id} not found");
        }
    }
}