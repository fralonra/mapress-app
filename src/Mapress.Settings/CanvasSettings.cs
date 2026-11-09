namespace Mapress.Settings;

public sealed class CanvasSettings : ISettings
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
        DocumentWidth = 400;
        DocumentHeight = 400;
        GridSpacing = 4;
        NodeHandleSize = 10;
        TranslateStep = 100;
        ZoomStep = 0.1;
    }
}
