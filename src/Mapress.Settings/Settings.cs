namespace Mapress.Settings;

public sealed class AppSettings
{
    public static readonly AppSettings Default = new()
    {
        DocumentWidth = DefaultValues.DocumentWidth,
        DocumentHeight = DefaultValues.DocumentHeight,
        TranslateStep = DefaultValues.TranslateStep,
        ZoomStep = DefaultValues.ZoomStep
    };

    public ushort DocumentWidth;
    public ushort DocumentHeight;

    public double TranslateStep;
    public double ZoomStep;

    public void Reset() { }
}