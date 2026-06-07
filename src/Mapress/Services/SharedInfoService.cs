using Avalonia;
using Mapress.Common;

namespace Mapress.Services;

public sealed class SharedInfoService : NotifyPropChanged
{
    public string? AppTips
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
    public bool RedrawFlag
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

    public static SharedInfoService Current { get; } = new();

    private SharedInfoService() { }

    public void RequestRedraw()
    {
        RedrawFlag = !RedrawFlag;
    }
}