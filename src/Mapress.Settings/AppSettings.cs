namespace Mapress.Settings;

public sealed class AppSettings : ISettings
{
    public bool DisplayStartupWindow;

    public AppSettings()
    {
        Reset();
    }

    public void Reset()
    {
        DisplayStartupWindow = true;
    }
}
