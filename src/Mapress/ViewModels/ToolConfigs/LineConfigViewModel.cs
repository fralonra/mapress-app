using System.Collections.ObjectModel;
using Mapress.Controls;
using Mapress.Tools;

namespace Mapress.ViewModels;

public partial class LineConfigViewModel() :
    SymbolConfigViewModelBase<LineSymbolSelect, LineTool, LineSymbolViewModel>(LineTool.ToolKey)
{
    protected override Collection<LineSymbolViewModel> ValidSymbols => LineSymbolSelect.Symbols;
}