using System;
using System.Collections.ObjectModel;
using Mapress.Controls;
using Mapress.Tools;
using ReactiveUI;

namespace Mapress.ViewModels;

public partial class PointConfigViewModel :
    SymbolConfigViewModelBase<PointSymbolSelect, PointTool, PointSymbolViewModel>
{
    protected override Collection<PointSymbolViewModel> ValidSymbols => PointSymbolSelect.Symbols;

    public PointConfigViewModel() : base(PointTool.ToolKey)
    {
        ShouldAddLabel = true;

        this.WhenAnyValue(x => x.ShouldAddLabel)
             .Subscribe(value => PointTool.AddLabelToNewMark = value);
    }
}