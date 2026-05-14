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

    public static readonly RoutedEvent<ValueChangedEventArgs<Rect>> BoundsChangedEvent =
        RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<Rect>>(nameof(BoundsChanged), RoutingStrategies.Bubble);

    public event EventHandler<ValueChangedEventArgs<Rect>> BoundsChanged
    {
        add => AddHandler(BoundsChangedEvent, value);
        remove => RemoveHandler(BoundsChangedEvent, value);
    }

    public static readonly RoutedEvent<PointerEventArgs> PointerDownEvent =
        RoutedEvent.Register<DrawingArea, PointerEventArgs>(nameof(PointerDown), RoutingStrategies.Bubble);

    public event EventHandler<PointerEventArgs> PointerDown
    {
        add => AddHandler(PointerDownEvent, value);
        remove => RemoveHandler(PointerDownEvent, value);
    }

    // public static readonly RoutedEvent<ValueChangedEventArgs<double>> ScaleChangedEvent =
    //     RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<double>>(nameof(ScaleChanged), RoutingStrategies.Bubble);

    // public event EventHandler<ValueChangedEventArgs<double>> ScaleChanged
    // {
    //     add => AddHandler(ScaleChangedEvent, value);
    //     remove => RemoveHandler(ScaleChangedEvent, value);
    // }

    private WriteableBitmap? _bitmap;
    // private Rect _paperBounds;
    // private Rect _viewportBounds;

    // private ushort _paperWidth = 0;
    // private ushort _paperHeight = 0;

    private double _scale = 1;
    public double Scale
    {
        get => _scale;
        set
        {
            if (SetAndRaise(ScaleProperty, ref _scale, value))
            {
                RequestRedraw();
            }
        }
    }

    private Rect _paper;
    public Rect Paper
    {
        get => _paper;
        set
        {
            if (SetAndRaise(PaperProperty, ref _paper, value))
            {
                RequestRedraw();
            }
        }
    }

    private Vector _translate = Vector.Zero;
    public Vector Translate
    {
        get => _translate;
        set
        {
            if (SetAndRaise(TranslateProperty, ref _translate, value))
            {
                RequestRedraw();
            }
        }
    }

    public DrawingArea()
    {
    }

    public override void Render(DrawingContext context)
    {
        RenderBackground(context);
        using (context.PushTransform(
            Matrix.CreateScale(Scale, Scale) *
            Matrix.CreateTranslation(Bounds.Width * 0.5, Bounds.Height * 0.5) *
            Matrix.CreateTranslation(Translate.X, Translate.Y)
        ))
        {
            RenderPaper(context);
            RenderDocument(context);
        }
    }

    public void RequestRedraw()
    {
        // AdjustCanvas();
        // Serilog.Log.Information($"draw pb {Paper} vb {Bounds} tx {Translate}");
        InvalidateVisual();
    }

    // public void SetPaperSize(ushort width, ushort height)
    // {
    //     // _paperWidth = width;
    //     // _paperHeight = height;
    //     _paperBounds = new Rect(-width * 0.5, -height * 0.5, width, height);
    // }

    // public void SetViewportBounds(Rect bounds)
    // {
    //     _viewportBounds = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
    // }

    // public void Translate(Vector translate)
    // {
    //     var halfPaperWidth = _paperWidth * _scale * 0.5;
    //     var halfPaperHeight = _paperHeight * _scale * 0.5;

    //     var maxHalfWidth = Math.Max(_viewportBounds.Width * 0.5, halfPaperWidth);
    //     var maxHalfHeight = Math.Max(_viewportBounds.Height * 0.5, halfPaperHeight);

    //     translate = new Vector(
    //         Math.Clamp(translate.X, -maxHalfWidth + halfPaperWidth, maxHalfWidth - halfPaperWidth),
    //         Math.Clamp(translate.Y, -maxHalfHeight + halfPaperHeight, maxHalfHeight - halfPaperHeight)
    //     );
    //     Serilog.Log.Information($"draw pb {_paperBounds} vb {_viewportBounds} tx {translate}");
    //     Translate = translate;
    // }

    // public void TranslateX(double x)
    // {
    //     Translate(Translate.WithX(Translate.X + x * TranslateMultiplier));
    // }

    // public void TranslateY(double y)
    // {
    //     Translate(Translate.WithY(Translate.Y + y * TranslateMultiplier));
    // }

    public void Update(byte[] rgbaData, int width, int height)
    {
        if (_bitmap == null || _bitmap.PixelSize.Width != width || _bitmap.PixelSize.Height != height)
        {
            _bitmap = new WriteableBitmap(
                new PixelSize(width, height),
                new Vector(96, 96),
                PixelFormat.Rgba8888,
                AlphaFormat.Premul);
        }

        using var lockedBitmap = _bitmap.Lock();
        Marshal.Copy(rgbaData, 0, lockedBitmap.Address, rgbaData.Length);
    }

    // public void Zoom(double delta)
    // {
    //     var step = _scale < 1 ? 0.5 : _scale > 2 ? 2 : 1;
    //     ZoomTo(_scale + step * delta);
    // }

    // public void ZoomTo(double scale)
    // {
    //     _scale = Math.Clamp(scale, 0.1, 4);
    //     RaiseEvent(new ValueChangedEventArgs<double>(ScaleChangedEvent, (double)_scale));
    // }

    // private void AdjustCanvas()
    // {
    //     var bounds = _viewportBounds.Union(_paperBounds * _scale);
    //     RaiseEvent(new ValueChangedEventArgs<Rect>(BoundsChangedEvent, bounds));
    // }

    private void RenderBackground(DrawingContext context)
    {
        context.DrawRectangle(Brushes.Gray, null, new Rect(Bounds.Size));
    }

    private void RenderDocument(DrawingContext context)
    {
        if (_bitmap != null)
        {
            context.DrawImage(_bitmap, Paper);
        }
    }

    private void RenderPaper(DrawingContext context)
    {
        context.DrawRectangle(Brushes.White, null, Paper);
    }
}
