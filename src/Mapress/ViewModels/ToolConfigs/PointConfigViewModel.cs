using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PointConfigViewModel : SymbolConfigViewModelBase<PointTool>
{
    [Reactive] private bool _hasMarkSelected;
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public PointConfigViewModel() : base(PointTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        var symbols = PointSymbolSelect.Symbols;

        if (service.LastPointSymbol is ulong symbolId &&
            service.LastPointSymbolSet is Guid symbolSetId)
        {
            _selectedSymbol = symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            _selectedSymbol = symbols.FirstOrDefault();
        }

        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
                service.LastPointSymbol = _selectedSymbol?.SymbolId;
                service.LastPointSymbolSet = _selectedSymbol?.SymbolSetId;
            });
    }
}