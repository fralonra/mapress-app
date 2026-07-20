using System;
using Avalonia;
using Mapress.Common;
using Mapress.Models;

namespace Mapress.Services;

public sealed class CanvasService : NotifyPropChanged
{
    public bool CursorFlag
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

    public static CanvasService Current { get; } = new();

    private CanvasService() { }

    public void RequestCursorChange()
    {
        CursorFlag = !CursorFlag;
    }

    public void RequestRedraw()
    {
        RedrawFlag = !RedrawFlag;
    }

    public static void Translate(CanvasModel canvas, Vector delta)
    {
        var scaledPaper = canvas.Paper * canvas.Scale;
        var halfPaperWidth = scaledPaper.Width * 0.5;
        var halfPaperHeight = scaledPaper.Height * 0.5;

        var maxHalfWidth = Math.Max(canvas.Viewport.Width * 0.5, halfPaperWidth);
        var maxHalfHeight = Math.Max(canvas.Viewport.Height * 0.5, halfPaperHeight);

        var minHalfWidth = Math.Min(canvas.Viewport.Width * 0.5, halfPaperWidth);
        var minHalfHeight = Math.Min(canvas.Viewport.Height * 0.5, halfPaperHeight);

        if (scaledPaper.Width < canvas.Viewport.Width)
        {
            delta = delta.WithX(0);
        }
        if (scaledPaper.Height < canvas.Viewport.Height)
        {
            delta = delta.WithY(0);
        }

        var translate = canvas.Translate + delta;

        canvas.Translate = translate
            .WithX(Math.Clamp(translate.X, -maxHalfWidth + minHalfWidth, maxHalfWidth - minHalfWidth))
            .WithY(Math.Clamp(translate.Y, -maxHalfHeight + minHalfHeight, maxHalfHeight - minHalfHeight));
    }

    public static void Zoom(CanvasModel canvas, double delta)
    {
        var step = canvas.Scale < 1 ? 0.5 : canvas.Scale > 2 ? 2 : 1;
        ZoomTo(canvas, canvas.Scale + step * delta);
    }

    public static void ZoomTo(CanvasModel canvas, double scale)
    {
        canvas.Scale = Math.Clamp(scale, 0.1, 10);
    }
}