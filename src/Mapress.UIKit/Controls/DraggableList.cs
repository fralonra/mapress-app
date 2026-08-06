using System;
using System.Threading.Tasks;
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
    public static readonly RoutedEvent<ItemMovedEventArgs> ItemMovedEvent =
    RoutedEvent.Register<DraggableList, ItemMovedEventArgs>(nameof(ItemMoved), RoutingStrategies.Bubble);
    public event EventHandler<ItemMovedEventArgs> ItemMoved
    {
        add => AddHandler(ItemMovedEvent, value);
        remove => RemoveHandler(ItemMovedEvent, value);
    }

    private int? _from;
    private int? _to;

    private ListBoxItem? _hoveredItem;

    protected override Type StyleKeyOverride => typeof(DraggableList);

    public DraggableList()
    {
        DragDrop.SetAllowDrop(this, true);
        DragDrop.AddDragOverHandler(this, DragOver);
        AddHandler(PointerPressedEvent, OnPointerPressedHandlerAsync, RoutingStrategies.Tunnel);
    }

    private void DragOver(object? sender, DragEventArgs e)
    {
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
                _to = index - 1;
            }
            else
            {
                _to = index;
            }
        }
        else
        {
            if (_from < index)
            {
                _to = index;
            }
            else
            {
                _to = index + 1;
            }
        }

        if (item != _hoveredItem)
        {
            _hoveredItem = item;
        }
        _hoveredItem.Classes.Set("insert-above", isTopHalf);
        _hoveredItem.Classes.Set("insert-below", !isTopHalf);
    }

    private async Task OnPointerPressedHandlerAsync(object? sender, PointerPressedEventArgs e)
    {
        if (!e.Pointer.IsPrimary)
        {
            return;
        }

        var item = ((Visual?)e.Source).FindAncestorOfType<ListBoxItem>();
        if (item is null)
        {
            return;
        }

        _hoveredItem = item;
        _from = IndexFromContainer(item);
        _to = _from;

        var result = await DragDrop.DoDragDropAsync(e, new DataTransfer(), DragDropEffects.Copy | DragDropEffects.Move);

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
            _hoveredItem = null;
        }
    }

    private void ClearIndicator()
    {
        _hoveredItem?.Classes.Remove("insert-above");
        _hoveredItem?.Classes.Remove("insert-below");
    }
}