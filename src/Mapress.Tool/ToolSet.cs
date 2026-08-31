using System.Collections.Generic;
using System.Linq;

namespace Mapress.Tool;

public sealed class ToolSet<T>()
{
    private readonly List<ITool<T>> _tools = [];

    public void AddTool(ITool<T> tool)
    {
        _tools.Add(tool);
    }

    public void AddTools(IEnumerable<ITool<T>> tools)
    {
        foreach (var tool in tools)
        {
            if (_tools.All(x => x.Name != tool.Name))
            {
                AddTool(tool);
            }
        }
    }

    public ITool<T>? GetTool(string key)
    {
        return _tools.FirstOrDefault(x => x.Name == key);
    }
}