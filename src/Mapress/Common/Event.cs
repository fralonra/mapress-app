using Avalonia.Interactivity;

namespace Mapress.Common;

public class ValueChangedEventArgs<T>(RoutedEvent routedEvent, T value) : RoutedEventArgs(routedEvent)
{
    public T Value { get; set; } = value;
}