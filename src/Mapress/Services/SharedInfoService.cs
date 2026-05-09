using System.ComponentModel;

namespace Mapress.Services;

public sealed class SharedInfoService
{
    private float _canvasScale = 1;

    public float CanvasScale
    {
        get => _canvasScale;
        set
        {
            if (_canvasScale != value)
            {
                _canvasScale = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanvasScale)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;

    public static SharedInfoService Current { get; } = new();
}