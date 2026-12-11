using System.ComponentModel;

namespace Mapress.Settings;

public sealed class MapressSettings : SettingsBase
{
    // App Behavior
    [DefaultValue(true)]
    public bool DisplayStartupWindow = true;

    // App Appearance
    [DefaultValue(ColorSchemeVariant.System)]
    public ColorSchemeVariant ColorSchemeVariant = ColorSchemeVariant.System;

    // Document
    [DefaultValue((ushort)400)]
    public ushort DocumentWidth = 400;
    [DefaultValue((ushort)400)]
    public ushort DocumentHeight = 400;

    // Canvas Appearance
    [DefaultValue(4d)]
    public double GridSpacing = 4;
    [DefaultValue(10d)]
    public double NodeHandleSize = 10;

    // Canvas Editing
    [DefaultValue(1d)]
    public double AutoSimplifyEpsilon = 1;
    [DefaultValue(true)]
    public bool AutoSimplifyPaths = true;

    // Canvas Interaction
    [DefaultValue(5d)]
    public double HitTestTolerance = 5;
    [DefaultValue(100d)]
    public double TranslateStep = 100;
    [DefaultValue(0.1d)]
    public double ZoomStep = 0.1;
}
