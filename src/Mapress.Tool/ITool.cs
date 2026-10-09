using Avalonia;
using Avalonia.Input;

namespace Mapress.Tool;

public interface ITool<T>
{
    string Name { get; }
    string ToolTip { get; }

    bool OnActivated();
    void OnKeyDown(Key key, KeyModifiers modifiers, T data);
    void OnKeyUp(Key key, KeyModifiers modifiers, T data);
    bool OnMotion(Point position, T data);
    bool OnPointerDown(Point position, T data);
    bool OnPointerUp(Point position, T data);
}