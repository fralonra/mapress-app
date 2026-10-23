using System;
using System.Threading.Tasks;
using Avalonia;
using Mapress.Common;

namespace Mapress.Services;

public sealed class SharedInfoService : NotifyPropChanged
{
    public string? AppTip
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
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
                OnPropChanged();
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
                OnPropChanged();
            }
        }
    }

    public static SharedInfoService Current { get; } = new();

    private SharedInfoService() { }

    public void SetTip(string? tip)
    {
        AppTip = tip;
    }

    public async Task SetTip(string? tip, TimeSpan duration)
    {
        await SetTip(tip, duration, false);
    }

    public async Task SetTip(string? tip, TimeSpan duration, bool reset)
    {
        var previousTip = AppTip;
        SetTip(tip);

        await Task.Delay(duration);

        SetTip(reset ? previousTip : null);
    }
}