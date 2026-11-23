using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LineConfigViewModel : SymbolConfigViewModelBase<LineTool>, ISymbolSetChangedNotify
{
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public LineConfigViewModel() : base(LineTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        ResetSymbols();

        var service = SymbolSetService.Current;
        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
                service.LastLineSymbol = SelectedSymbol?.SymbolId;
                service.LastLineSymbolSet = SelectedSymbol?.SymbolSetId;
            });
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
        var symbols = LineSymbolSelect.Symbols;

        if (service.LastLineSymbol is ulong symbolId &&
            service.LastLineSymbolSet is Guid symbolSetId)
        {
            SelectedSymbol = symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            SelectedSymbol = symbols.FirstOrDefault();
        }
    }
}