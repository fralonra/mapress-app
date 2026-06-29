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

public partial class PointConfigViewModel : ToolConfigViewModelBase<PointTool>
{
    private readonly ObservableCollection<SymbolViewModel> _symbols;
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolViewModel? _selectedSymbol;

    public PointConfigViewModel() : base(PointTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        _symbols = new ObservableCollection<SymbolViewModel>(
            SymbolSetService.Current.Symbols().Select(x => new SymbolViewModel(x))
        );
        Symbols = new(_symbols);

        Trace.Assert(Symbols.Count > 0, "No usable palettes found");

        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
            });
    }
}