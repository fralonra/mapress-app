using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Mapress.Tool;
using Mapress.Tools;

namespace Mapress.Services;

public sealed class ToolService
{
    private readonly ToolSet<ToolData> _toolSet = new();

    public ReadOnlyObservableCollection<ITool<ToolData>> Tools => new(_toolSet.Tools);

    public ToolBase? Tool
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

    public void AddTools(IEnumerable<ToolBase> tools)
    {
        _toolSet.AddTools(tools);
    }
}