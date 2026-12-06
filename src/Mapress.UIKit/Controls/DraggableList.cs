using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Mapress.UIKit.Controls;

public class ItemMovedEventArgs(RoutedEvent routedEvent, int from, int to) : RoutedEventArgs(routedEvent)
{
    public int From => from;
    public int To => to;
}

public sealed class DraggableList : ListBox
{
    private static readonly double _minDragDistance = 4;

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
        DragDrop.SetAllowDrop(this, true);
        DragDrop.AddDragOverHandler(this, DragOver);

        AddHandler(PointerPressedEvent, OnPointerPressedHandler, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, OnPointerReleasedHandler, RoutingStrategies.Tunnel);
        PointerMoved += OnPointerMovedHandlerAsync;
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
    }

    private async void OnPointerMovedHandlerAsync(object? sender, PointerEventArgs e)
    {
        if (_isDragging || _pressedEvent is null)
        {
            return;
        }

        var pressedPosition = _pressedEvent.GetPosition(this);
        var currentPosition = e.GetPosition(this);
        if (Math.Abs(currentPosition.X - pressedPosition.X) <= _minDragDistance ||
            Math.Abs(currentPosition.Y - pressedPosition.Y) <= _minDragDistance)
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

        _pressedEvent = e;
    }

    private void OnPointerReleasedHandler(object? sender, PointerEventArgs e)
    {
        _isDragging = false;
        _hoveredItem = null;
        _pressedEvent = null;
    }

    private void ClearIndicator()
    {
        _hoveredItem?.Classes.Remove("insert-above");
        _hoveredItem?.Classes.Remove("insert-below");
    }
}