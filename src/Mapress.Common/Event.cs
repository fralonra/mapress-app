using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mapress.Common;

public class PaperPointerEventArgs(RoutedEvent routedEvent) : RoutedEventArgs(routedEvent)
{
    public required Point Position;

    public int ClickCount;
    public PointerPointProperties? Properties;

    public bool IsPrimary => Properties is not null &&
        (Properties.Value.IsLeftButtonPressed ||
        Properties.Value.PointerUpdateKind == PointerUpdateKind.LeftButtonReleased);
}

public class ValueChangedEventArgs<T>(RoutedEvent routedEvent, T value) : RoutedEventArgs(routedEvent)
{
    public T Value => value;
}