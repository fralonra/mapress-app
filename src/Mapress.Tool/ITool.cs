using Avalonia.Input;
using Mapress.Common;

namespace Mapress.Tool;

public interface ITool<T>
{
    string Name { get; }
    string ToolTip { get; }

    void OnActivated();
    void OnKeyDown(Key key, KeyModifiers modifiers, T data);
    void OnKeyUp(Key key, KeyModifiers modifiers, T data);
    void OnMotion(PaperPointerEventArgs e, T data);
    void OnPointerDown(PaperPointerEventArgs e, T data);
    void OnPointerUp(PaperPointerEventArgs e, T data);
}