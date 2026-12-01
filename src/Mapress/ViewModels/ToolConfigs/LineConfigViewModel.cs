using System;
using System.Collections.ObjectModel;
using Mapress.Controls;
using Mapress.Tools;
using ReactiveUI;

namespace Mapress.ViewModels;

public partial class LineConfigViewModel :
    SymbolConfigViewModelBase<LineSymbolSelect, LineTool, LineSymbolViewModel>
{
    protected override Collection<LineSymbolViewModel> ValidSymbols => LineSymbolSelect.Symbols;

    public LineConfigViewModel() : base(LineTool.ToolKey)
    {
        this.WhenAnyValue(x => x.ShouldAddLabel)
             .Subscribe(value => LineTool.AddLabelToNewMark = value);
    }
}