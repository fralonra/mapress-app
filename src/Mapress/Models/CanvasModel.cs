using System.ComponentModel;
using Avalonia;
using Avalonia.Input;

namespace Mapress.Models;

public sealed class CanvasModel()
{
    public Cursor Cursor
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cursor)));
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
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Paper)));
            }
        }
    }
    public Vector Size
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Size)));
            }
        }
    }
    public double Scale
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Scale)));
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
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Translate)));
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
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Viewport)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;

    public bool IsPointInsidePaper(Point point)
    {
        return point.X >= 0 && point.X <= Paper.Width && point.Y >= 0 && point.Y <= Paper.Height;
    }
}