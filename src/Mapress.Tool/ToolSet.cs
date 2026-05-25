using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Mapress.Tool;

public sealed class ToolSet<T>
{
    private readonly ObservableCollection<ITool<T>> _tools = [];
    public ReadOnlyObservableCollection<ITool<T>> Tools { get; }

    public ToolSet()
    {
        Tools = new(_tools);
    }

    public void AddTool(ITool<T> tool)
    {
        _tools.Add(tool);
    }

    public void AddTools(IEnumerable<ITool<T>> tools)
    {
        foreach (var tool in tools)
        {
            if (Tools.All(x => x.Name != tool.Name))
            {
                AddTool(tool);
            }
        }
    }
}