using System;
using System.Collections.Generic;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService : StoreServiceBase<LayerModel>
{
    private readonly Dictionary<Guid, ulong> _idMap = [];

    public override Guid Register(LayerModel data)
    {
        var id = base.Register(data);

        _idMap.Add(id, data.Id);

        return id;
    }

    public override void Remove(Guid id)
    {
        _idMap.Remove(id);

        base.Remove(id);
    }

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public ulong? GetId(Guid id)
    {
        return _idMap.GetValueOrDefault(id);
    }

    public bool IsRaster(Guid id)
    {
        return Get(id)?.IsRaster() ?? false;
    }

    public bool IsVector(Guid id)
    {
        return Get(id)?.IsVector() ?? false;
    }
}