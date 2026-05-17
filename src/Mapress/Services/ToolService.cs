using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Mapress.Tool;
using Mapress.Tools;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class ToolService
{
    private readonly Dictionary<string, Control> _configs = [];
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

    public void AddTool(ToolBase tool)
    {
        _toolSet.AddTool(tool);
    }

    public void AddTools(IEnumerable<ToolBase> tools)
    {
        _toolSet.AddTools(tools);
    }

    public Control? GetConfig(string key)
    {
        return _configs.GetValueOrDefault(key);
    }

    public ITool<ToolData>? GetTool(string key)
    {
        return _toolSet.Tools.FirstOrDefault(x => x.Name == key);
    }

    public void RegisterConfig(string key, Control config)
    {
        _configs.Add(key, config);
    }
}