using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LineConfigViewModel : SymbolConfigViewModelBase<LineTool>
{
    [Reactive] private bool _hasMarkSelected;
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public LineConfigViewModel() : base(LineTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        var symbols = LineSymbolSelect.Symbols;

        if (service.LastLineSymbol is ulong symbolId &&
            service.LastLineSymbolSet is Guid symbolSetId)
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
                service.LastLineSymbol = _selectedSymbol?.SymbolId;
                service.LastLineSymbolSet = _selectedSymbol?.SymbolSetId;
            });
    }
}