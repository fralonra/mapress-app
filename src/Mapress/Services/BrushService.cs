namespace Mapress.Services;

public sealed class BrushService : StoreServiceBase<Brush.Brush>
{
    public static BrushService Current { get; } = new();

    private BrushService()
    {
    }
}