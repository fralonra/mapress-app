using System.ComponentModel;

namespace Mapress.Services;

public sealed class SharedInfoService
{
    public float CanvasScale
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanvasScale)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;

    public static SharedInfoService Current { get; } = new();
}