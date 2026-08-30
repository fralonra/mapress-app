using Mapress.Tools;

namespace Mapress.ViewModels;

public partial class LabelConfigViewModel : SymbolConfigViewModelBase<LabelTool>
{
    public LabelConfigViewModel() : base(LabelTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }
    }
}