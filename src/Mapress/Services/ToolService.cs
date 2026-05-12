using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Mapress.Tool;

namespace Mapress.Services;

public sealed class ToolService
{
    private readonly ToolSet _toolSet = new();

    public ReadOnlyObservableCollection<ITool> Tools => new(_toolSet.Tools);

    public ITool? Tool
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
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