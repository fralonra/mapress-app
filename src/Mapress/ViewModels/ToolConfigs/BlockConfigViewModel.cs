using System;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockConfigViewModel : SymbolConfigViewModelBase<BlockTool>
{
    [Reactive] private bool _hasMarkSelected;
    [Reactive] private SymbolViewModel? _selectedSymbol;

    [Reactive] private bool _canEditInteriors;
    [Reactive] private bool _isInteriorMode;

    public BlockConfigViewModel() : base(BlockTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        var symbols = BlockSymbolSelect.Symbols;

        if (service.LastBlockSymbol is ulong symbolId &&
            service.LastBlockSymbolSet is Guid symbolSetId)
        {
            _selectedSymbol = symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            _selectedSymbol = symbols.FirstOrDefault();
        }

        this.WhenAnyValue(x => x.IsInteriorMode)
            .Subscribe(value => _tool.IsInteriorMode = value);
        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
                service.LastBlockSymbol = _selectedSymbol?.SymbolId;
                service.LastBlockSymbolSet = _selectedSymbol?.SymbolSetId;
            });

        var markPipeline = _tool.WhenAnyValue(x => x.MarkId)
            .Subscribe(value => CanEditInteriors = value is not null);
        var modePipeline = _tool.WhenAnyValue(x => x.IsInteriorMode)
            .Subscribe(value => IsInteriorMode = value);
        this.WhenActivated(d =>
        {
            markPipeline.DisposeWith(d);
            modePipeline.DisposeWith(d);
        });
    }
}