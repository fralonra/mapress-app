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

    public void SetTip(string? tip, TimeSpan duration)
    {
        SetTip(tip, duration, false);
    }

    public async void SetTip(string? tip, TimeSpan duration, bool reset)
    {
        var previousTip = AppTip;
        SetTip(tip);

        try
        {
            await Task.Delay(duration);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error($"Failed to set app tip: {ex}");
        }

        SetTip(reset ? previousTip : null);
    }
}