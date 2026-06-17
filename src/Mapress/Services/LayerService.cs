using System;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService : StoreServiceBase<LayerModel>
{
    public static LayerService Current { get; } = new();

    private LayerService() { }

    public bool IsRaster(Guid id)
    {
        return Get(id)?.IsRaster() ?? false;
    }

    public bool IsVector(Guid id)
    {
        return Get(id)?.IsVector() ?? false;
    }
}