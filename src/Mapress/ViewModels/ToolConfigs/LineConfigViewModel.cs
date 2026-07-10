using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LineConfigViewModel : ToolConfigViewModelBase<LineTool>
{
    private readonly ObservableCollection<SymbolViewModel> _symbols;
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolViewModel? _selectedSymbol;

    public LineConfigViewModel() : base(LineTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        _symbols = new ObservableCollection<SymbolViewModel>(
            service.SymbolLines().Select(x => new SymbolViewModel(x))
        );
        Symbols = new(_symbols);

        Trace.Assert(Symbols.Count > 0, "No usable symbols found");

        if (service.LastLineSymbol is ulong symbolId &&
            service.LastLineSymbolSet is Guid symbolSetId)
        {
            _selectedSymbol = Symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            _selectedSymbol = Symbols.FirstOrDefault();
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