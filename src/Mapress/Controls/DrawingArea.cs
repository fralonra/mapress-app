using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Mapress.Common;
using Mapress.Tool;

namespace Mapress.Controls;

public sealed class DrawingArea : Control
{
    public static readonly DirectProperty<DrawingArea, bool> AutoRedrawProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, bool>(
            nameof(AutoRedraw),
            o => o.AutoRedraw,
            (o, v) => o.AutoRedraw = v);
    public static readonly DirectProperty<DrawingArea, double> BrushSizeProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, double>(
            nameof(BrushSize),
            o => o.BrushSize,
            (o, v) => o.BrushSize = v);
    public static readonly DirectProperty<DrawingArea, bool> BrushVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, bool>(
            nameof(BrushVisible),
            o => o.BrushVisible,
            (o, v) => o.BrushVisible = v);
    public static readonly DirectProperty<DrawingArea, double> GridSpacingProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, double>(
            nameof(GridSpacing),
            o => o.GridSpacing,
            (o, v) => o.GridSpacing = v);
    public static readonly DirectProperty<DrawingArea, bool> GridVisibleProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, bool>(
            nameof(GridVisible),
            o => o.GridVisible,
            (o, v) => o.GridVisible = v);
    public static readonly DirectProperty<DrawingArea, double> NodeHandleSizeProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, double>(
            nameof(NodeHandleSize),
            o => o.NodeHandleSize,
            (o, v) => o.NodeHandleSize = v);
    public static readonly DirectProperty<DrawingArea, double> ScaleProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, double>(
            nameof(Scale),
            o => o.Scale,
            (o, v) => o.Scale = v);
    public static readonly DirectProperty<DrawingArea, Vector> TranslateProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, Vector>(
            nameof(Translate),
            o => o.Translate,
            (o, v) => o.Translate = v);
    public static readonly DirectProperty<DrawingArea, Rect> PaperProperty =
        AvaloniaProperty.RegisterDirect<DrawingArea, Rect>(
            nameof(Paper),
            o => o.Paper,
            (o, v) => o.Paper = v);

    public static readonly RoutedEvent<PaperPointerEventArgs> PaperPointerDownEvent =
        RoutedEvent.Register<DrawingArea, PaperPointerEventArgs>(nameof(PaperPointerDown), RoutingStrategies.Bubble);
    public event EventHandler<PaperPointerEventArgs> PaperPointerDown
    {
        add => AddHandler(PaperPointerDownEvent, value);
        remove => RemoveHandler(PaperPointerDownEvent, value);
    }

    public static readonly RoutedEvent<PaperPointerEventArgs> PaperPointerMoveEvent =
        RoutedEvent.Register<DrawingArea, PaperPointerEventArgs>(nameof(PaperPointerMove), RoutingStrategies.Bubble);
    public event EventHandler<PaperPointerEventArgs> PaperPointerMove
    {
        add => AddHandler(PaperPointerMoveEvent, value);
        remove => RemoveHandler(PaperPointerMoveEvent, value);
    }

    public static readonly RoutedEvent<PaperPointerEventArgs> PaperPointerUpEvent =
        RoutedEvent.Register<DrawingArea, PaperPointerEventArgs>(nameof(PaperPointerUp), RoutingStrategies.Bubble);
    public event EventHandler<PaperPointerEventArgs> PaperPointerUp
    {
        add => AddHandler(PaperPointerUpEvent, value);
        remove => RemoveHandler(PaperPointerUpEvent, value);
    }

    private readonly IBrush _brushAuxiliary;
    private readonly Pen _penAuxiliary;
    private readonly Pen _penAuxiliaryDash;
    private readonly Pen _penHighlight;

    private WriteableBitmap? _bitmap;
    private Rect _documentBounds;

    private Rect[]? _bboxes;
    private Point[]? _highlightNodes;
    private Point[][]? _lineSegments;
    private AuxiliaryPrimitive[]? _toolAuxiliaries;

    private Point _cursorPosition;
    private Point _cursorPositionInPaper;

    public bool AutoRedraw
    {
        get;
        set
        {
            SetAndRaise(AutoRedrawProperty, ref field, value);
        }
    }
    public double BrushSize
    {
        get;
        set
        {
            if (SetAndRaise(BrushSizeProperty, ref field, value))
            {
                if (BrushVisible && AutoRedraw)
                {
                    RequestRedraw();
                }
            }
        }
    }
    public bool BrushVisible
    {
        get;
        set
        {
            if (SetAndRaise(BrushVisibleProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
            }
        }
    }
    public double GridSpacing
    {
        get;
        set
        {
            if (SetAndRaise(GridSpacingProperty, ref field, value))
            {
                if (GridVisible && AutoRedraw)
                {
                    RequestRedraw();
                }
            }
        }
    } = 1;
    public bool GridVisible
    {
        get;
        set
        {
            if (SetAndRaise(GridVisibleProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
            }
        }
    }
    public double NodeHandleSize
    {
        get;
        set
        {
            if (SetAndRaise(NodeHandleSizeProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
            }
        }
    } = 1;
    public double Scale
    {
        get;
        set
        {
            if (SetAndRaise(ScaleProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
                SetCursorInPaperAndRaise(PaperPointerMoveEvent);
            }
        }
    } = 1;
    public Rect Paper
    {
        get;
        set
        {
            if (SetAndRaise(PaperProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
                SetCursorInPaperAndRaise(PaperPointerMoveEvent);
            }
        }
    }
    public Vector Translate
    {
        get;
        set
        {
            if (SetAndRaise(TranslateProperty, ref field, value))
            {
                if (AutoRedraw)
                {
                    RequestRedraw();
                }
                SetCursorInPaperAndRaise(PaperPointerMoveEvent);
            }
        }
    }

    public DrawingArea()
    {
        _brushAuxiliary = new SolidColorBrush(Colors.White);
        _penAuxiliary = new Pen(Brushes.Gray, 1.0);
        _penAuxiliaryDash = new Pen(Brushes.Gray, 1.0)
        {
            DashStyle = new DashStyle([4, 2], 0)
        };
        _penHighlight = new Pen(Brushes.DodgerBlue, 2.0);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        SetCursorInPaperAndRaise(PaperPointerMoveEvent, e);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        SetCursorInPaperAndRaise(PaperPointerDownEvent, e);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        SetCursorInPaperAndRaise(PaperPointerUpEvent, e);
    }

    public override void Render(DrawingContext context)
    {
        RenderBackground(context);

        var renderOptions = new RenderOptions
        {
            BitmapInterpolationMode = BitmapInterpolationMode.HighQuality,
        };
        context.PushRenderOptions(renderOptions);

        using (context.PushTransform(
            Matrix.CreateScale(Scale, Scale) *
            Matrix.CreateTranslation(Bounds.Width * 0.5, Bounds.Height * 0.5) *
            Matrix.CreateTranslation(Translate.X, Translate.Y)
        ))
        {
            RenderPaper(context);
        }

        using (context.PushTransform(
            Matrix.CreateTranslation(Bounds.Width * 0.5, Bounds.Height * 0.5)
        ))
        {
            RenderDocument(context);
        }

        RenderBoundingBoxes(context);
        RenderToolAuxiliaries(context);
        RenderLineSegements(context);
        RenderHighlightNodes(context);
        RenderGrids(context);
        RenderBrush(context);
    }

    public void RequestRedraw()
    {
        InvalidateVisual();
    }

    public void UpdateBoundingBoxes(Rect[]? bboxes)
    {
        _bboxes = bboxes;
    }

    public void UpdateDocument(Backend.VecRaw raw, Rect bounds)
    {
        _documentBounds = bounds;

        var width = (int)Math.Round(bounds.Width);
        var height = (int)Math.Round(bounds.Height);

        var buffer = Utils.GenerateSpan<byte>(raw);
        if (buffer.Length != height * width * 4)
        {
            return;
        }

        if (_bitmap is null || _bitmap.PixelSize.Width != width || _bitmap.PixelSize.Height != height)
        {
            _bitmap = new WriteableBitmap(
                new PixelSize(width, height),
                new Vector(96, 96),
                PixelFormat.Rgba8888,
                AlphaFormat.Premul
            );
        }

        using var lockedBitmap = _bitmap.Lock();
        unsafe
        {
            buffer.CopyTo(new Span<byte>(
                lockedBitmap.Address.ToPointer(),
                height * lockedBitmap.RowBytes)
            );
        }
    }

    public void UpdateHighlightNodes(Point[]? nodes)
    {
        _highlightNodes = nodes;
    }

    public void UpdateLineSegments(Point[][]? segments)
    {
        _lineSegments = segments;
    }

    public void UpdateToolAuxiliaries(AuxiliaryPrimitive[]? auxiliaries)
    {
        _toolAuxiliaries = auxiliaries;
    }

    private void DrawAuxiliaryLine(DrawingContext context, Point[] path, IPen pen)
    {
        Point? lastPoint = null;
        for (int i = 0; i < path.Length; i++)
        {
            var point = path[i];
            if (lastPoint is not null)
            {
                context.DrawLine(
                    pen,
                    PaperToViewport(point),
                    PaperToViewport((Point)lastPoint)
                );
            }

            lastPoint = point;
        }
    }

    private Point PaperToViewport(Point origin)
    {
        return new Point(PaperToViewportX(origin.X), PaperToViewportY(origin.Y));
    }

    private double PaperToViewportX(double value)
    {
        return (value + Paper.Left) * Scale - Bounds.Left + Bounds.Width * 0.5 + Translate.X;
    }

    private double PaperToViewportY(double value)
    {
        return (value + Paper.Top) * Scale - Bounds.Top + Bounds.Height * 0.5 + Translate.Y;
    }

    private void RenderBackground(DrawingContext context)
    {
        context.FillRectangle(Brushes.LightGray, new Rect(Bounds.Size));
    }

    private void RenderBoundingBoxes(DrawingContext context)
    {
        if (_bboxes is null)
        {
            return;
        }

        foreach (var bounds in _bboxes)
        {
            var rect = new Rect(
                PaperToViewport(bounds.TopLeft),
                PaperToViewport(bounds.BottomRight)
            );

            context.DrawRectangle(null, _penAuxiliaryDash, rect);
        }
    }

    private void RenderBrush(DrawingContext context)
    {
        if (!BrushVisible || BrushSize <= 0)
        {
            return;
        }

        var radius = BrushSize * Scale * 0.5;
        context.DrawEllipse(
            null,
            _penAuxiliary,
            _cursorPosition,
            radius,
            radius
        );
    }

    private void RenderDocument(DrawingContext context)
    {
        if (_bitmap is not null)
        {
            context.DrawImage(_bitmap, _documentBounds);
        }
    }

    private void RenderGrids(DrawingContext context)
    {
        if (!GridVisible)
        {
            return;
        }

        var paperLeft = PaperToViewportX(0);
        var paperRight = PaperToViewportX(Paper.Width);
        var paperTop = PaperToViewportY(0);
        var paperBottom = PaperToViewportY(Paper.Height);

        for (var i = 0.0; i < Paper.Width; i += GridSpacing)
        {
            var x = PaperToViewportX(i);
            if (x <= paperLeft || x > paperRight)
            {
                continue;
            }
            context.DrawLine(_penAuxiliary, new(x, paperTop), new(x, paperBottom));
        }

        for (var i = 0.0; i < Paper.Height; i += GridSpacing)
        {
            var y = PaperToViewportY(i);
            if (y <= paperTop || y > paperBottom)
            {
                continue;
            }
            context.DrawLine(_penAuxiliary, new(paperLeft, y), new(paperRight, y));
        }
    }

    private void RenderHighlightNodes(DrawingContext context)
    {
        if (_highlightNodes is null)
        {
            return;
        }

        foreach (var node in _highlightNodes)
        {
            var center = PaperToViewport(node);
            var rect = new Rect(
                center.X - NodeHandleSize * 0.5,
                center.Y - NodeHandleSize * 0.5,
                NodeHandleSize, NodeHandleSize
            );
            context.DrawRectangle(_brushAuxiliary, _penHighlight, rect);
        }
    }

    private void RenderLineSegements(DrawingContext context)
    {
        if (_lineSegments is null)
        {
            return;
        }

        foreach (var line in _lineSegments)
        {
            if (line is null)
            {
                continue;
            }

            DrawAuxiliaryLine(context, line, _penAuxiliary);

            for (int i = 0; i < line.Length; i++)
            {
                var point = line[i];
                var center = PaperToViewport(point);
                var rect = new Rect(
                    center.X - NodeHandleSize * 0.5,
                    center.Y - NodeHandleSize * 0.5,
                    NodeHandleSize, NodeHandleSize
                );
                context.DrawRectangle(_brushAuxiliary, _penAuxiliary, rect);
            }
        }
    }

    private void RenderPaper(DrawingContext context)
    {
        context.FillRectangle(Brushes.White, Paper);
    }

    private void RenderToolAuxiliaries(DrawingContext context)
    {
        if (_toolAuxiliaries is null)
        {
            return;
        }

        foreach (var auxiliary in _toolAuxiliaries)
        {
            if (auxiliary is AuxiliaryLine line)
            {
                DrawAuxiliaryLine(context, line.Data, _penAuxiliary);
            }
            else if (auxiliary is AuxiliaryLineDash lineDash)
            {
                DrawAuxiliaryLine(context, lineDash.Data, _penAuxiliaryDash);
            }
            else if (auxiliary is AuxiliaryRect rect)
            {
                context.DrawRectangle(
                    null, _penAuxiliary,
                    new(PaperToViewport(rect.Data.TopLeft), PaperToViewport(rect.Data.BottomRight))
                );
            }
            else if (auxiliary is AuxiliaryRectDash rectDash)
            {
                context.DrawRectangle(
                    null, _penAuxiliaryDash,
                    new(PaperToViewport(rectDash.Data.TopLeft), PaperToViewport(rectDash.Data.BottomRight))
                );
            }
            else if (auxiliary is AuxiliaryRectSolid rectSolid)
            {
                context.DrawRectangle(
                    _brushAuxiliary, _penAuxiliary,
                    new(PaperToViewport(rectSolid.Data.TopLeft), PaperToViewport(rectSolid.Data.BottomRight))
                );
            }
        }
    }

    private void SetCursorInPaperAndRaise(RoutedEvent routedEvent)
    {
        SetCursorInPaperAndRaise(routedEvent, null);
    }

    private void SetCursorInPaperAndRaise(RoutedEvent routedEvent, PointerEventArgs? pointerEvent)
    {
        if (pointerEvent is not null)
        {
            _cursorPosition = pointerEvent.GetPosition(this);
        }
        _cursorPositionInPaper = ViewportToPaper(_cursorPosition);

        var ev = new PaperPointerEventArgs(routedEvent)
        {
            Position = _cursorPositionInPaper,
            Properties = pointerEvent?.Properties
        };
        if (pointerEvent is PointerPressedEventArgs pressedEvent)
        {
            ev.ClickCount = pressedEvent.ClickCount;
        }

        RaiseEvent(ev);
    }

    private Point ViewportToPaper(Point origin)
    {
        var x = (Bounds.Left - Bounds.Width * 0.5 + origin.X - Translate.X) / Scale - Paper.Left;
        var y = (Bounds.Top - Bounds.Height * 0.5 + origin.Y - Translate.Y) / Scale - Paper.Top;

        return new Point(x, y);
    }
}
