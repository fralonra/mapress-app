using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockConfigViewModel : SymbolConfigViewModelBase<BlockTool>, ISymbolSetChangedNotify
{
    [Reactive] private SymbolViewModel? _selectedSymbol;

    [Reactive] private bool _canEditInteriors;
    [Reactive] private bool _isInteriorMode;

    public BlockConfigViewModel() : base(BlockTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        ResetSymbols();

        var service = SymbolSetService.Current;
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

        Disposables.Add(markPipeline);
        Disposables.Add(modePipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        SymbolSetService.Current.UnRegisterSymbolSetWatcher(this);
    }

    public void OnSymbolSetRegistered(Guid id)
    {
        ResetSymbols();
    }

    public void OnSymbolSetRemoved(Guid id)
    {
        ResetSymbols();
    }

    private void ResetSymbols()
    {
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
    }
}