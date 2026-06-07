using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService : StoreServiceBase<LayerModel>
{
    public static LayerService Current { get; } = new();

    private LayerService() { }
}