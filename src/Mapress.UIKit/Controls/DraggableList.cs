using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Mapress.UIKit.Controls;

public class ItemMovedEventArgs(RoutedEvent routedEvent, int from, int to) : RoutedEventArgs(routedEvent)
{
    public int From => from;
    public int To => to;
}

public sealed class DraggableList : ListBox
{
    private const double EdgeThreshold = 48;
    private const double MaxViewportsPerSecond = 1.2;
    private const double MinDragDistance = 4;

    public static readonly DirectProperty<DraggableList, bool> IsReversedProperty =
        AvaloniaProperty.RegisterDirect<DraggableList, bool>(
            nameof(IsReversed),
            o => o.IsReversed,
            (o, v) => o.IsReversed = v);

    public static readonly RoutedEvent<ItemMovedEventArgs> ItemMovedEvent =
        RoutedEvent.Register<DraggableList, ItemMovedEventArgs>(nameof(ItemMoved), RoutingStrategies.Bubble);
    public event EventHandler<ItemMovedEventArgs> ItemMoved
    {
        add => AddHandler(ItemMovedEvent, value);
        remove => RemoveHandler(ItemMovedEvent, value);
    }

    private bool _isDragging;

    private int? _from;
    private int? _to;

    private readonly DispatcherTimer _autoScrollTimer;
    private double _autoScrollVelocity;
    private long _lastTick;

    private ListBoxItem? _hoveredItem;
    private PointerPressedEventArgs? _pressedEvent;

    public bool IsReversed
    {
        get;
        set
        {
            SetAndRaise(IsReversedProperty, ref field, value);
        }
    }

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return new SpaceIgnoreListBoxItem();
    }

    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<SpaceIgnoreListBoxItem>(item, out recycleKey);
    }

    public DraggableList()
    {
        _autoScrollTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _autoScrollTimer.Tick += OnAutoScrollTick;

        DragDrop.SetAllowDrop(this, true);
        DragDrop.AddDragLeaveHandler(this, DragLeave);
        DragDrop.AddDragOverHandler(this, DragOver);
        DragDrop.AddDropHandler(this, Drop);

        AddHandler(PointerPressedEvent, OnPointerPressedHandler, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnPointerReleasedHandler, RoutingStrategies.Tunnel);

        PointerMoved += OnPointerMovedHandlerAsync;
        Unloaded += (_, _) => StopAutoScroll();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key.Equals(Key.Up) ||
            e.Key.Equals(Key.Down) ||
            e.Key.Equals(Key.Home) ||
            e.Key.Equals(Key.End))
        {
            return;
        }

        // TODO: support key up/down in reversed mode

        base.OnKeyDown(e);
    }

    private void ClearIndicator()
    {
        _hoveredItem?.Classes.Remove("insert-above");
        _hoveredItem?.Classes.Remove("insert-below");
    }

    private void DragLeave(object? sender, DragEventArgs e)
    {
        if (!_isDragging || _pressedEvent is null)
        {
            return;
        }

        StopAutoScroll();
    }

    private void DragOver(object? sender, DragEventArgs e)
    {
        if (!_isDragging || _pressedEvent is null)
        {
            return;
        }

        var item = ((Visual?)e.Source).FindAncestorOfType<ListBoxItem>();
        if (item != _hoveredItem && _hoveredItem is not null)
        {
            ClearIndicator();
            _hoveredItem = null;
        }

        if (item is null)
        {
            return;
        }

        var index = IndexFromContainer(item);
        var isTopHalf = e.GetPosition(item).Y < item.Bounds.Height * 0.5;
        if (isTopHalf)
        {
            if (_from < index)
            {
                _to = IsReversed ? index : index - 1;
            }
            else if (_from > index)
            {
                _to = IsReversed ? index + 1 : index;
            }
            else
            {
                _to = _from;
            }
        }
        else
        {
            if (_from > index)
            {
                _to = IsReversed ? index : index + 1;
            }
            else if (_from < index)
            {
                _to = IsReversed ? index - 1 : index;
            }
            else
            {
                _to = _from;
            }
        }

        if (item != _hoveredItem)
        {
            _hoveredItem = item;
        }
        _hoveredItem.Classes.Set("insert-above", isTopHalf);
        _hoveredItem.Classes.Set("insert-below", !isTopHalf);

        UpdateAutoScroll(e.GetPosition(this).Y);
    }

    private void Drop(object? sender, DragEventArgs e)
    {
        if (!_isDragging || _pressedEvent is null)
        {
            return;
        }

        StopAutoScroll();
    }

    private bool IsInputControlFocused(PointerPressedEventArgs e)
    {
        if (e.Source is Visual sourceVisual)
        {
            if (sourceVisual is TextBox ||
                sourceVisual.FindAncestorOfType<TextBox>() is not null ||
                sourceVisual.FindAncestorOfType<NumericUpDown>() is not null ||
                sourceVisual.FindAncestorOfType<ComboBox>() is not null ||
                sourceVisual.FindAncestorOfType<Slider>() is not null)
            {
                return true;
            }
        }

        var focusedElement = TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement();
        if (focusedElement is TextBox focusedTextBox && this.IsVisualAncestorOf(focusedTextBox))
        {
            return true;
        }

        return false;
    }

    private void OnAutoScrollTick(object? sender, EventArgs e)
    {
        if (Scroll is null)
        {
            StopAutoScroll();
            return;
        }

        var now = Stopwatch.GetTimestamp();
        var elapsed = Math.Min((now - _lastTick) / (double)Stopwatch.Frequency, 0.05);

        _lastTick = now;

        var maxY = Math.Max(0, Scroll.Extent.Height - Scroll.Viewport.Height);
        var oldY = Scroll.Offset.Y;
        var newY = Math.Clamp(
            oldY + _autoScrollVelocity * elapsed,
            0,
            maxY
        );

        if (Math.Abs(newY - oldY) < 0.01)
        {
            StopAutoScroll();
            return;
        }

        Scroll.Offset = new Vector(Scroll.Offset.X, newY);
    }

    private async void OnPointerMovedHandlerAsync(object? sender, PointerEventArgs e)
    {
        if (_isDragging || _pressedEvent is null)
        {
            return;
        }

        var pressedPosition = _pressedEvent.GetPosition(this);
        var currentPosition = e.GetPosition(this);
        if (Math.Abs(currentPosition.X - pressedPosition.X) <= MinDragDistance ||
            Math.Abs(currentPosition.Y - pressedPosition.Y) <= MinDragDistance)
        {
            return;
        }

        var item = ((Visual?)_pressedEvent.Source).FindAncestorOfType<ListBoxItem>();
        if (item is null)
        {
            return;
        }

        _isDragging = true;
        _from = IndexFromContainer(item);

        var result = await DragDrop.DoDragDropAsync(_pressedEvent, new DataTransfer(), DragDropEffects.Move);

        if (result == DragDropEffects.Move)
        {
            if (_from is null || _to is null)
            {
                return;
            }

            if (_from != _to)
            {
                RaiseEvent(new ItemMovedEventArgs(ItemMovedEvent, (int)_from, (int)_to));
            }

            _from = null;
            _to = null;

            ClearIndicator();
            _isDragging = false;
            _hoveredItem = null;
            _pressedEvent = null;
        }
    }

    private void OnPointerPressedHandler(object? sender, PointerPressedEventArgs e)
    {
        if (!e.Pointer.IsPrimary)
        {
            return;
        }

        if (IsInputControlFocused(e))
        {
            _isDragging = false;
            _hoveredItem = null;
            _pressedEvent = null;
            return;
        }

        _pressedEvent = e;
    }

    private void OnPointerReleasedHandler(object? sender, PointerEventArgs e)
    {
        _isDragging = false;
        _hoveredItem = null;
        _pressedEvent = null;
    }

    private void StopAutoScroll()
    {
        _autoScrollVelocity = 0;
        _autoScrollTimer.Stop();
    }

    private void UpdateAutoScroll(double pointerY)
    {
        if (Scroll is null ||
            Scroll.Viewport.Height <= 0 ||
            Bounds.Height <= 0)
        {
            StopAutoScroll();
            return;
        }

        var edge = Math.Min(EdgeThreshold, Bounds.Height / 2);
        var maxSpeed = Scroll.Viewport.Height * MaxViewportsPerSecond;

        if (pointerY < edge)
        {
            var intensity = Math.Clamp((edge - pointerY) / edge, 0, 1);
            _autoScrollVelocity = -maxSpeed * intensity;
        }
        else if (pointerY > Bounds.Height - edge)
        {
            var intensity = Math.Clamp((pointerY - (Bounds.Height - edge)) / edge, 0, 1);
            _autoScrollVelocity = maxSpeed * intensity;
        }
        else
        {
            _autoScrollVelocity = 0;
        }

        if (Math.Abs(_autoScrollVelocity) < 0.01)
        {
            StopAutoScroll();
            return;
        }

        if (!_autoScrollTimer.IsEnabled)
        {
            _lastTick = Stopwatch.GetTimestamp();
            _autoScrollTimer.Start();
        }
    }
}