using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Mapress.Controls;

public class OffsetChangedEventArgs(RoutedEvent routedEvent, Vector offset) : RoutedEventArgs(routedEvent)
{
    public Vector Offset { get; set; } = offset;
}

public sealed class Minimap : Control
{
    public static readonly DirectProperty<Minimap, double> CanvasHeightProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(CanvasHeight),
            o => o.CanvasHeight,
            (o, v) => o.CanvasHeight = v);
    public static readonly DirectProperty<Minimap, double> CanvasWidthProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(CanvasWidth),
            o => o.CanvasWidth,
            (o, v) => o.CanvasWidth = v);
    public static readonly DirectProperty<Minimap, double> CanvasXProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(CanvasX),
            o => o.CanvasX,
            (o, v) => o.CanvasX = v);
    public static readonly DirectProperty<Minimap, double> CanvasYProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(CanvasY),
            o => o.CanvasY,
            (o, v) => o.CanvasY = v);
    public static readonly DirectProperty<Minimap, double> ContainerHeightProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ContainerHeight),
            o => o.ContainerHeight,
            (o, v) => o.ContainerHeight = v);
    public static readonly DirectProperty<Minimap, double> ContainerWidthProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ContainerWidth),
            o => o.ContainerWidth,
            (o, v) => o.ContainerWidth = v);
    public static readonly DirectProperty<Minimap, double> ViewportHeightProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ViewportHeight),
            o => o.ViewportHeight,
            (o, v) => o.ViewportHeight = v);
    public static readonly DirectProperty<Minimap, double> ViewportWidthProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ViewportWidth),
            o => o.ViewportWidth,
            (o, v) => o.ViewportWidth = v);
    public static readonly DirectProperty<Minimap, double> ViewportXProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ViewportX),
            o => o.ViewportX,
            (o, v) => o.ViewportX = v);
    public static readonly DirectProperty<Minimap, double> ViewportYProperty =
        AvaloniaProperty.RegisterDirect<Minimap, double>(
            nameof(ViewportY),
            o => o.ViewportY,
            (o, v) => o.ViewportY = v);

    public static readonly RoutedEvent<OffsetChangedEventArgs> OffsetChangedEvent =
        RoutedEvent.Register<Minimap, OffsetChangedEventArgs>(nameof(OffsetChanged), RoutingStrategies.Bubble);
    public event EventHandler<OffsetChangedEventArgs> OffsetChanged
    {
        add => AddHandler(OffsetChangedEvent, value);
        remove => RemoveHandler(OffsetChangedEvent, value);
    }

    private Point? _cursorPosition;
    private double _ratio = 1;

    public double CanvasHeight
    {
        get;
        set
        {
            if (SetAndRaise(CanvasHeightProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double CanvasWidth
    {
        get;
        set
        {
            if (SetAndRaise(CanvasWidthProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double CanvasX
    {
        get;
        set
        {
            if (SetAndRaise(CanvasXProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double CanvasY
    {
        get;
        set
        {
            if (SetAndRaise(CanvasYProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ContainerHeight
    {
        get;
        set
        {
            if (SetAndRaise(ContainerHeightProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ContainerWidth
    {
        get;
        set
        {
            if (SetAndRaise(ContainerWidthProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ViewportHeight
    {
        get;
        set
        {
            if (SetAndRaise(ViewportHeightProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ViewportWidth
    {
        get;
        set
        {
            if (SetAndRaise(ViewportWidthProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ViewportX
    {
        get;
        set
        {
            if (SetAndRaise(ViewportXProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }
    public double ViewportY
    {
        get;
        set
        {
            if (SetAndRaise(ViewportYProperty, ref field, value))
            {
                InvalidateVisual();
            }
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (_cursorPosition is null)
        {
            return;
        }

        var currentPosition = e.GetPosition(this);
        var offset = (Vector)(Point)(currentPosition - _cursorPosition) / _ratio;
        RaiseEvent(new OffsetChangedEventArgs(OffsetChangedEvent, offset));

        _cursorPosition = currentPosition;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);

        _cursorPosition = e.GetPosition(this);
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);

        _cursorPosition = null;
    }

    public override void Render(DrawingContext context)
    {
        var isHorizontal = ContainerWidth >= ContainerHeight;

        double widgetX = 0;
        double widgetY = 0;
        double widgetWidth = Bounds.Width;
        double widgetHeight = Bounds.Height;

        if (isHorizontal)
        {
            _ratio = Bounds.Width / ContainerWidth;
            widgetHeight = _ratio * ContainerHeight;
            widgetY = (Bounds.Height - widgetHeight) * 0.5;
        }
        else
        {
            _ratio = Bounds.Height / ContainerHeight;
            widgetWidth = _ratio * ContainerWidth;
            widgetX = (Bounds.Width - widgetWidth) * 0.5;
        }

        var canvasX = _ratio * CanvasX;
        var canvasY = _ratio * CanvasY;
        var canvasWidth = _ratio * CanvasWidth;
        var canvasHeight = _ratio * CanvasHeight;

        var viewportX = _ratio * ViewportX;
        var viewportY = _ratio * ViewportY;
        var viewportWidth = _ratio * ViewportWidth;
        var viewportHeight = _ratio * ViewportHeight;

        // Serilog.Log.Debug($"ratio {_ratio}");
        // Serilog.Log.Debug($"wx {widgetX} wy {widgetY}");
        // Serilog.Log.Debug($"ww {widgetWidth} wh {widgetHeight}");
        // Serilog.Log.Debug($"cx {canvasX} cy {canvasY}");
        // Serilog.Log.Debug($"cw {canvasWidth} ch {canvasHeight}");
        // Serilog.Log.Debug($"vx {viewportX} vy {viewportY}");
        // Serilog.Log.Debug($"vw {viewportWidth} vh {viewportHeight}");

        context.FillRectangle(
            Brushes.Gray,
            new(widgetX, widgetY, widgetWidth, widgetHeight)
        );

        context.DrawRectangle(
            Brushes.White,
            new Pen(Brushes.Black, 1),
            new(widgetX + canvasX + 1, widgetY + canvasY + 1, canvasWidth - 2, canvasHeight - 2)
        );

        context.DrawRectangle(
            null,
            new Pen(Brushes.Black, 2),
            new(widgetX + viewportX + 2, widgetY + viewportY + 2, viewportWidth - 4, viewportHeight - 4)
        );
    }
}