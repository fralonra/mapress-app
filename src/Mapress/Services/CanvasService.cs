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

    public static void TranslateStep(CanvasModel canvas, double x, double y)
    {
        TranslateTo(
            canvas,
            canvas.Translate
                .WithX(canvas.Translate.X + x)
                .WithY(canvas.Translate.Y + y)
        );
    }

    public static void TranslateTo(CanvasModel canvas, Vector translate)
    {
        var halfPaperWidth = canvas.Paper.Width * canvas.Scale * 0.5;
        var halfPaperHeight = canvas.Paper.Height * canvas.Scale * 0.5;

        var maxHalfWidth = Math.Max(canvas.Viewport.Width * 0.5, halfPaperWidth);
        var maxHalfHeight = Math.Max(canvas.Viewport.Height * 0.5, halfPaperHeight);

        var minHalfWidth = Math.Min(canvas.Viewport.Width * 0.5, halfPaperWidth);
        var minHalfHeight = Math.Min(canvas.Viewport.Height * 0.5, halfPaperHeight);

        translate = new Vector(
            Math.Clamp(translate.X, -maxHalfWidth + minHalfWidth, maxHalfWidth - minHalfWidth),
            Math.Clamp(translate.Y, -maxHalfHeight + minHalfHeight, maxHalfHeight - minHalfHeight)
        );
        // Serilog.Log.Information($"mw {maxHalfWidth} pw {minHalfWidth} vp {canvas.Viewport.Width}");
        // Serilog.Log.Information($"draw pb {canvas.Paper} vb {canvas.Viewport} tx {translate}");
        canvas.Translate = translate;
    }

    // public static void TranslateX(CanvasModel canvas, double x)
    // {
    //     TranslateTo(canvas, canvas.Translate.WithX(canvas.Translate.X + x * _translateMultiplier));
    // }

    // public static void TranslateY(CanvasModel canvas, double y)
    // {
    //     TranslateTo(canvas, canvas.Translate.WithY(canvas.Translate.Y + y * _translateMultiplier));
    // }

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