using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using Mapress.Common;
using Mapress.Tool;
using Mapress.Tools;

namespace Mapress.Services;

public sealed class ToolService : NotifyPropChanged
{
    private readonly Dictionary<string, Func<Control>> _configs = [];
    private readonly ToolSet<ToolData> _toolSet = new();

    public ReadOnlyObservableCollection<ITool<ToolData>> Tools => _toolSet.Tools;

    public ToolBase? Tool
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }

    public static ToolService Current { get; } = new();

    private ToolService() { }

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
        var factory = _configs.GetValueOrDefault(key);
        return factory is null ? null : factory();
    }

    public ITool<ToolData>? GetTool(string key)
    {
        return _toolSet.Tools.FirstOrDefault(x => x.Name == key);
    }

    public void RegisterConfig(string key, Func<Control> factory)
    {
        _configs[key] = factory;
    }
}