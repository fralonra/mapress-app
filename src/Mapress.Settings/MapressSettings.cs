using System.ComponentModel;

namespace Mapress.Settings;

public sealed class MapressSettings : SettingsBase
{
    // App Behavior
    [DefaultValue(true)]
    public bool DisplayStartupWindow;

    // App Appearance
    [DefaultValue(ColorSchemeVariant.System)]
    public ColorSchemeVariant ColorSchemeVariant;

    // Document
    [DefaultValue(400)]
    public ushort DocumentWidth;
    [DefaultValue(400)]
    public ushort DocumentHeight;

    // Canvas Appearance
    [DefaultValue(4)]
    public double GridSpacing;
    [DefaultValue(10)]
    public double NodeHandleSize;

    // Canvas Interaction
    [DefaultValue(100)]
    public double TranslateStep;
    [DefaultValue(0.1)]
    public double ZoomStep;
}
