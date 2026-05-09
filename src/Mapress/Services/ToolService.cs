using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Mapress.Tool;

namespace Mapress.Services;

public sealed class ToolService
{
    private readonly ToolSet _toolSet = new();

    private ITool? _currentTool;

    public ReadOnlyObservableCollection<ITool> Tools => new(_toolSet.Tools);

    public ITool? Tool
    {
        get => _currentTool;
        set
        {
            if (_currentTool != value)
            {
                _currentTool = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tool)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;

    public static ToolService Current { get; } = new();

    public void AddTools(IEnumerable<ITool> tools)
    {
        _toolSet.AddTools(tools);
    }
}