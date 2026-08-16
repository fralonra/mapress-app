using System;
using System.Collections.Generic;
using Avalonia;
using Mapress.Common;
using Mapress.Models;
using Mapress.Tool;

namespace Mapress.Services;

public sealed class CanvasService : NotifyPropChanged
{
    public readonly List<Point> HighlightNodes = [];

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
    public AuxiliaryPrimitive[]? ToolAuxiliaries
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

    public void SetToolAuxiliaries(AuxiliaryPrimitive[]? auxiliaries)
    {
        ToolAuxiliaries = auxiliaries;
    }

    public static Rect ProcessedPaper(CanvasModel canvas)
    {
        return (canvas.Paper * canvas.Scale).Translate(canvas.Translate);
    }

    public static void Translate(CanvasModel canvas, Vector delta)
    {
        var paper = ProcessedPaper(canvas);

        var widthDiff = Math.Abs(paper.Width - canvas.Viewport.Width);
        var heightDiff = Math.Abs(paper.Height - canvas.Viewport.Height);

        var translate = canvas.Translate + delta;

        canvas.Translate = translate
            .WithX(Math.Clamp(translate.X, -widthDiff * 0.5, widthDiff * 0.5))
            .WithY(Math.Clamp(translate.Y, -heightDiff * 0.5, heightDiff * 0.5));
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