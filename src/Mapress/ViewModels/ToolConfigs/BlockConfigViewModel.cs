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

public partial class BlockConfigViewModel : ToolConfigViewModelBase<BlockTool>
{
    private readonly ObservableCollection<SymbolViewModel> _symbols;
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolViewModel? _selectedSymbol;

    public BlockConfigViewModel() : base(BlockTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        _symbols = new ObservableCollection<SymbolViewModel>(
            service.SymbolBlocks().Select(x => new SymbolViewModel(x))
        );
        Symbols = new(_symbols);

        Trace.Assert(Symbols.Count > 0, "No usable symbols found");

        if (service.LastBlockSymbol is ulong symbolId &&
            service.LastBlockSymbolSet is Guid symbolSetId)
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
                service.LastBlockSymbol = _selectedSymbol?.SymbolId;
                service.LastBlockSymbolSet = _selectedSymbol?.SymbolSetId;
            });
    }
}