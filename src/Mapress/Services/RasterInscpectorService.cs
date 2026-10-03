using Avalonia;
using Mapress.Common;

namespace Mapress.Services;

public sealed class RasterInspectorService : NotifyPropChanged
{
    public int Index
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
    public bool Inspected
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
    public Point Position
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
    public double Value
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

    public static RasterInspectorService Current { get; } = new();

    private RasterInspectorService() { }
}