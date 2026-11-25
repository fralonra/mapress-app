using Mapress.Tools;

namespace Mapress.ViewModels;

public partial class LabelConfigViewModel : ToolConfigViewModelBase<LabelTool>
{
    public LabelConfigViewModel() : base(LabelTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }
    }
}