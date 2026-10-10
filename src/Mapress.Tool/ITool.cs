using Avalonia;
using Avalonia.Input;

namespace Mapress.Tool;

public interface ITool<T>
{
    string Name { get; }
    string ToolTip { get; }

    void OnActivated();
    void OnKeyDown(Key key, KeyModifiers modifiers, T data);
    void OnKeyUp(Key key, KeyModifiers modifiers, T data);
    void OnMotion(Point position, T data);
    void OnPointerDown(Point position, T data);
    void OnPointerUp(Point position, T data);
}