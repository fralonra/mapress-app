using Mapress.Settings;

namespace Mapress.Services;

public sealed class SettingService
{
    public readonly CanvasSettings CanvasSettings = new();
    public readonly SystemSettings SystemSettings = new();

    public static SettingService Current { get; } = new();

    private SettingService() { }
}