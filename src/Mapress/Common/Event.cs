using Avalonia;
using Avalonia.Interactivity;

namespace Mapress.Common;

public class PaperPointerEventArgs(RoutedEvent routedEvent, Point position) : RoutedEventArgs(routedEvent)
{
    public Point Position { get; set; } = position;
}

public class ValueChangedEventArgs<T>(RoutedEvent routedEvent, T value) : RoutedEventArgs(routedEvent)
{
    public T Value { get; set; } = value;
}