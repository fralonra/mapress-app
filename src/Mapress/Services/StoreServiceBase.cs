using System;
using System.Collections.Generic;
using DynamicData.Kernel;

public abstract class StoreServiceBase<T>
{
    protected readonly Dictionary<Guid, T> _store = [];

    public virtual void Clear()
    {
        _store.Clear();
    }

    public virtual T? Get(Guid id)
    {
        if (!_store.ContainsKey(id))
        {
            Serilog.Log.Warning($"Get: {typeof(T)} {id} not found");
            return default;
        }
        return _store.GetValueOrDefault(id);
    }

    public virtual List<KeyValuePair<Guid, T>> List()
    {
        return _store.AsList();
    }

    public virtual Guid Register(T data)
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

    public virtual void Remove(Guid id)
    {
        if (!_store.Remove(id))
        {
            Serilog.Log.Warning($"Remove: {typeof(T)} {id} not found");
        }
        else
        {
            Serilog.Log.Information($"Remove: {typeof(T)} {id}");
        }
    }
}