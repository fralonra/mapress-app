namespace Mapress.ViewModels.ToolConfigs;

public class ToolConfigViewModelBase(string name) : ViewModelBase
{
    protected string Name = name;
}