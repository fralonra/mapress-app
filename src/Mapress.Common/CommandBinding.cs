using System.Windows.Input;
using Avalonia.Input;

namespace Mapress.Common;

public sealed class CommandBinding(string header, ICommand action)
{
    public ICommand Action { get; } = action;
    public string Header { get; } = header;
    public KeyGesture? Hotkey { get; }

    public CommandBinding(
        string header,
        KeyGesture hotkey,
        ICommand action
    ) : this(header, action)
    {
        Hotkey = hotkey;
    }
}