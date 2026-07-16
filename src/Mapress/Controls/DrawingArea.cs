using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Mapress.Common;

namespace Mapress.Controls;

public sealed class DrawingArea : Control
{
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

    public static readonly RoutedEvent<ValueChangedEventArgs<double>> ScaleChangedEvent =
    RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<double>>(nameof(ScaleChanged), RoutingStrategies.Bubble);
    public event EventHandler<ValueChangedEventArgs<double>> ScaleChanged
    {
        add => AddHandler(ScaleChangedEvent, value);
        remove => RemoveHandler(ScaleChangedEvent, value);
    }

    private WriteableBitmap? _bitmap;
    private double _bitmapWidth;
    private double _bitmapHeight;

    private Rect[]? _bboxes;
    private Point _cursorPosition;
    private Point _cursorPositionInPaper;

    public double Scale
    {
        get;
        set
        {
            if (SetAndRaise(ScaleProperty, ref field, value))
            {
                RequestRedraw();
                SetCursorInPaperAndRaise(PaperPointerMoveEvent);
                RaiseEvent(new ValueChangedEventArgs<double>(ScaleChangedEvent, value));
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
                RequestRedraw();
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
                RequestRedraw();
                SetCursorInPaperAndRaise(PaperPointerMoveEvent);
            }
        }
    }

    public DrawingArea()
    {
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        _cursorPosition = e.GetPosition(this);
        SetCursorInPaperAndRaise(PaperPointerMoveEvent);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        _cursorPosition = e.GetPosition(this);
        SetCursorInPaperAndRaise(PaperPointerDownEvent);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        _cursorPosition = e.GetPosition(this);
        SetCursorInPaperAndRaise(PaperPointerUpEvent);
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
    }

    public void SetCursorInPaperAndRaise(RoutedEvent routedEvent)
    {
        _cursorPositionInPaper = ViewportToPaper(_cursorPosition);
        RaiseEvent(new PaperPointerEventArgs(routedEvent, _cursorPositionInPaper));
    }

    public void RequestRedraw()
    {
        InvalidateVisual();
    }

    public void UpdateBoundingBoxes(Rect[]? bboxes)
    {
        _bboxes = bboxes;
    }

    public void UpdateDocument(byte[] rgbaData, Rect bounds)
    {
        _bitmapWidth = bounds.Width;
        _bitmapHeight = bounds.Height;

        var width = (int)_bitmapWidth;
        var height = (int)_bitmapHeight;

        if (_bitmap == null || _bitmap.PixelSize.Width != width || _bitmap.PixelSize.Height != height)
        {
            _bitmap = new WriteableBitmap(
                new PixelSize(width, height),
                new Vector(96, 96),
                PixelFormat.Rgba8888,
                AlphaFormat.Premul
            );
        }

        using var lockedBitmap = _bitmap.Lock();
        Marshal.Copy(rgbaData, 0, lockedBitmap.Address, rgbaData.Length);
    }

    private Point PaperToViewport(Point origin)
    {
        var x = (origin.X + Paper.Left) * Scale - Bounds.Left + Bounds.Width * 0.5 + Translate.X;
        var y = (origin.Y + Paper.Top) * Scale - Bounds.Top + Bounds.Height * 0.5 + Translate.Y;

        return new Point(x, y);
    }

    private void RenderBackground(DrawingContext context)
    {
        context.DrawRectangle(Brushes.Gray, null, new Rect(Bounds.Size));
    }

    private void RenderBoundingBoxes(DrawingContext context)
    {
        if (_bboxes is null)
        {
            return;
        }

        foreach (var bounds in _bboxes)
        {
            var pen = new Pen(Brushes.Gray, 1.0)
            {
                DashStyle = new DashStyle([4, 2], 0)
            };
            var rect = new Rect(
                PaperToViewport(bounds.TopLeft),
                PaperToViewport(bounds.BottomRight)
            );

            context.DrawRectangle(null, pen, rect);
        }
    }

    private void RenderDocument(DrawingContext context)
    {
        if (_bitmap != null)
        {
            var drawingPaper = new Rect(
                Math.Max(Paper.X * Scale, -_bitmapWidth * 0.5),
                Math.Max(Paper.Y * Scale, -_bitmapHeight * 0.5),
                _bitmapWidth,
                _bitmapHeight
            );
            // var drawingPaper = (Paper * Scale).Intersect(Bounds);
            // Serilog.Log.Debug($"draw image paper {Paper * Scale}");
            // Serilog.Log.Debug($"draw image bounds {Bounds}");
            // Serilog.Log.Debug($"draw image {drawingPaper}");
            context.DrawImage(_bitmap, drawingPaper);
        }
    }

    private void RenderPaper(DrawingContext context)
    {
        context.DrawRectangle(Brushes.White, null, Paper);
    }

    private Point ViewportToPaper(Point origin)
    {
        var x = (Bounds.Left - Bounds.Width * 0.5 + origin.X - Translate.X) / Scale - Paper.Left;
        var y = (Bounds.Top - Bounds.Height * 0.5 + origin.Y - Translate.Y) / Scale - Paper.Top;

        return new Point(x, y);
    }
}
