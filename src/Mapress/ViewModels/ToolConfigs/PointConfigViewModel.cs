using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PointConfigViewModel : SymbolConfigViewModelBase<PointTool>, ISymbolSetChangedNotify
{
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public PointConfigViewModel() : base(PointTool.ToolKey)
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
                service.LastPointSymbol = _selectedSymbol?.SymbolId;
                service.LastPointSymbolSet = _selectedSymbol?.SymbolSetId;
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
    }
}