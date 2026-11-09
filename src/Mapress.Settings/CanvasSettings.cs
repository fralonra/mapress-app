namespace Mapress.Settings;

public sealed class CanvasSettings
{
    public ushort DocumentWidth;
    public ushort DocumentHeight;

    public double GridSpacing;
    public double NodeHandleSize;

    public double TranslateStep;
    public double ZoomStep;

    public CanvasSettings()
    {
        Reset();
    }

    public void Reset()
    {
        DocumentWidth = DefaultValues.DocumentWidth;
        DocumentHeight = DefaultValues.DocumentHeight;
        GridSpacing = DefaultValues.GridSpacing;
        NodeHandleSize = DefaultValues.NodeHandleSize;
        TranslateStep = DefaultValues.TranslateStep;
        ZoomStep = DefaultValues.ZoomStep;
    }
}

static class DefaultValues
{
    public const ushort DocumentWidth = 400;
    public const ushort DocumentHeight = 400;

    public const double GridSpacing = 4;
    public const double NodeHandleSize = 10;

    public const double TranslateStep = 100;
    public const double ZoomStep = 0.1;
}