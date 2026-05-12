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
using Mapress.Services;
using Mapress.Tools;

namespace Mapress.Controls;

public class DrawingArea : Control
{
    // public static readonly StyledProperty<ushort> PaperWidthProperty =
    //     AvaloniaProperty.Register<DrawingArea, ushort>(nameof(PaperWidth), defaultValue: 0);

    // public ushort PaperWidth
    // {
    //     get => GetValue(PaperWidthProperty);
    //     set
    //     {
    //         SetValue(PaperWidthProperty, value);
    //         SetPaperSize(value, PaperHeight);
    //     }
    // }

    // public static readonly StyledProperty<ushort> PaperHeightProperty =
    //     AvaloniaProperty.Register<DrawingArea, ushort>(nameof(PaperHeight), defaultValue: 0);

    // public ushort PaperHeight
    // {
    //     get => GetValue(PaperHeightProperty);
    //     set
    //     {
    //         SetValue(PaperHeightProperty, value);
    //         SetPaperSize(PaperWidth, value);
    //     }
    // }

    public static readonly RoutedEvent<ValueChangedEventArgs<Rect>> BoundsChangedEvent =
        RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<Rect>>("BoundsChanged", RoutingStrategies.Bubble);

    public event EventHandler<ValueChangedEventArgs<Rect>> BoundsChanged
    {
        add => AddHandler(BoundsChangedEvent, value);
        remove => RemoveHandler(BoundsChangedEvent, value);
    }

    // public static readonly RoutedEvent<ValueChangedEventArgs<Cursor>> CursorChangedEvent =
    //     RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<Cursor>>("CursorChanged", RoutingStrategies.Bubble);

    // public event EventHandler<ValueChangedEventArgs<Cursor>> CursorChanged
    // {
    //     add => AddHandler(CursorChangedEvent, value);
    //     remove => RemoveHandler(CursorChangedEvent, value);
    // }

    public static readonly RoutedEvent<ValueChangedEventArgs<float>> ScaleChangedEvent =
        RoutedEvent.Register<DrawingArea, ValueChangedEventArgs<float>>("ValueChanged", RoutingStrategies.Bubble);

    public event EventHandler<ValueChangedEventArgs<float>> ScaleChanged
    {
        add => AddHandler(ScaleChangedEvent, value);
        remove => RemoveHandler(ScaleChangedEvent, value);
    }

    private const double _translateMultiplier = 100;

    private WriteableBitmap? _bitmap;
    private Rect _paperBounds;
    private Rect _viewportBounds;

    private ushort _paperWidth = 0;
    private ushort _paperHeight = 0;

    private double _scale = 1;
    private Vector _translate = Vector.Zero;

    public DrawingArea()
    {
        // ToolService.Current.PropChanged += ToolPropChanged;
    }

    public override void Render(DrawingContext context)
    {
        RenderBackground(context);
        using (context.PushTransform(
            Matrix.CreateScale(_scale, _scale) *
            Matrix.CreateTranslation(Bounds.Width * 0.5, Bounds.Height * 0.5) *
            Matrix.CreateTranslation(_translate.X, _translate.Y)
        ))
        {
            RenderPaper(context);
            RenderDocument(context);
        }
    }

    public void RequestRedraw()
    {
        AdjustCanvas();
        InvalidateVisual();
    }

    public void SetPaperSize(ushort width, ushort height)
    {
        _paperWidth = width;
        _paperHeight = height;
        _paperBounds = new Rect(-_paperWidth * 0.5, -_paperHeight * 0.5, _paperWidth, _paperHeight);
    }

    public void SetViewportBounds(Rect bounds)
    {
        _viewportBounds = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
    }

    public void Translate(Vector translate)
    {
        translate = new Vector(
            Math.Clamp(translate.X, _viewportBounds.Left - _paperBounds.Left * _scale, _viewportBounds.Right - _paperBounds.Right * _scale),
            Math.Clamp(translate.Y, _viewportBounds.Top - _paperBounds.Top * _scale, _viewportBounds.Bottom - _paperBounds.Bottom * _scale)
        );
        Serilog.Log.Information($"draw pb {_paperBounds} vb {_viewportBounds} tx {translate}");
        _translate = translate;
    }

    public void TranslateX(double x)
    {
        Translate(_translate.WithX(_translate.X + x * _translateMultiplier));
    }

    public void TranslateY(double y)
    {
        Translate(_translate.WithY(_translate.Y + y * _translateMultiplier));
    }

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

    public void Zoom(double delta)
    {
        var step = _scale < 1 ? 0.5 : _scale > 2 ? 2 : 1;
        ZoomTo(_scale + step * delta);
    }

    public void ZoomTo(double scale)
    {
        _scale = Math.Clamp(scale, 0.1, 4);
        RaiseEvent(new ValueChangedEventArgs<float>(ScaleChangedEvent, (float)_scale));
    }

    // private void ToolPropChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    // {
    //     if (e.PropertyName == nameof(ToolService.Tool))
    //     {
    //         Serilog.Log.Debug("Tool changed to {Tool}", ToolService.Current.Tool?.Name ?? "null");
    //         if (ToolService.Current.Tool is IMapressTool tool)
    //         {
    //             Cursor = CursorHelper.CreateFromIcon(tool.Icon, PixelPoint.Origin);
    //         }
    //         else
    //         {
    //             Cursor = Cursor.Default;
    //         }
    //         RaiseEvent(new ValueChangedEventArgs<Cursor>(CursorChangedEvent, Cursor));
    //     }
    // }

    private void AdjustCanvas()
    {
        var bounds = _viewportBounds.Union(_paperBounds * _scale);
        RaiseEvent(new ValueChangedEventArgs<Rect>(BoundsChangedEvent, bounds));
    }

    private void RenderBackground(DrawingContext context)
    {
        context.DrawRectangle(Brushes.Gray, null, new Rect(Bounds.Size));
    }

    private void RenderDocument(DrawingContext context)
    {
        if (_bitmap != null)
        {
            context.DrawImage(_bitmap, _paperBounds);
        }
    }

    private void RenderPaper(DrawingContext context)
    {
        context.DrawRectangle(Brushes.White, null, _paperBounds);
    }
}
