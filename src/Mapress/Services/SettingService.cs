using Mapress.Settings;

namespace Mapress.Services;

public sealed class SettingService
{
    public readonly AppSettings Settings = AppSettings.Default;

    public static SettingService Current { get; } = new();

    private SettingService() { }
}