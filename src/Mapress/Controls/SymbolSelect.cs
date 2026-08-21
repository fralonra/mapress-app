using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public abstract class SymbolSelectBase : ComboBox
{
    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public SymbolSelectBase()
    {
        var symbols = GetSymbols();
        ItemsSource = new ReadOnlyObservableCollection<SymbolViewModel>(symbols);

        Trace.Assert(symbols.Count > 0, "No usable symbols found");
    }

    public abstract ObservableCollection<SymbolViewModel> GetSymbols();
}

public sealed class BlockSymbolSelect : SymbolSelectBase
{
    public static readonly ObservableCollection<SymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolBlocks()
            .Select(x => new SymbolViewModel(x))
    );

    public override ObservableCollection<SymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class LineSymbolSelect : SymbolSelectBase
{
    public static readonly ObservableCollection<SymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolLines()
            .Select(x => new SymbolViewModel(x))
    );

    public override ObservableCollection<SymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class PointSymbolSelect : SymbolSelectBase
{
    public static readonly ObservableCollection<SymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolPoints()
            .Select(x => new SymbolViewModel(x))
    );

    public override ObservableCollection<SymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}