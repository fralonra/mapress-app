using System.ComponentModel;
using Avalonia;

namespace Mapress.Services;

public sealed class SharedInfoService
{
    public string? AppTips
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AppTips)));
            }
        }
    }
    public Point? CanvasPointerPosition
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanvasPointerPosition)));
            }
        }
    }
    public double CanvasScale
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