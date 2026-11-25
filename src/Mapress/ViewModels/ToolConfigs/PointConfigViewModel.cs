using System.Collections.ObjectModel;
using Mapress.Controls;
using Mapress.Tools;

namespace Mapress.ViewModels;

public partial class PointConfigViewModel() :
    SymbolConfigViewModelBase<PointSymbolSelect, PointTool, PointSymbolViewModel>(PointTool.ToolKey)
{
    protected override Collection<PointSymbolViewModel> ValidSymbols => PointSymbolSelect.Symbols;
}