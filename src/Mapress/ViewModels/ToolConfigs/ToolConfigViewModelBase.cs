using Mapress.Services;
using Mapress.Tools;

namespace Mapress.ViewModels.ToolConfigs;

public abstract class ToolConfigViewModelBase<T> : ViewModelBase
    where T : ToolBase
{
    protected T? _tool;

    public ToolConfigViewModelBase(string key)
    {
        var tool = ToolService.Current.GetTool(key);
        if (tool is T t)
        {
            _tool = t;
        }
    }
}