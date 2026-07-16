using Avalonia;
using Avalonia.Input;
using Mapress.Common;

namespace Mapress.Models;

public sealed class CanvasModel : NotifyPropChanged
{
    public Cursor Cursor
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
    } = Cursor.Default;
    public Rect Paper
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
    // public Vector Size
    // {
    //     get;
    //     set
    //     {
    //         if (field != value)
    //         {
    //             field = value;
    //             OnPropChanged();
    //         }
    //     }
    // }
    public double Scale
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
    public Vector Translate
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
    public Rect Viewport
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

    public bool IsPointInsidePaper(Point point)
    {
        return point.X >= 0 && point.X <= Paper.Width && point.Y >= 0 && point.Y <= Paper.Height;
    }
}