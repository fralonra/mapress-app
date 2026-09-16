using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Mapress.Models;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public abstract class SymbolSelectBase<T> : ComboBox
    where T : SymbolViewModel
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
        ItemsSource = new ReadOnlyObservableCollection<T>(symbols);

        Trace.Assert(symbols.Count > 0, "No usable symbols found");
    }

    public abstract ObservableCollection<T> GetSymbols();
}

public sealed class BlockSymbolSelect : SymbolSelectBase<BlockSymbolViewModel>
{
    public static readonly ObservableCollection<BlockSymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolBlocks()
            .Select(x => new BlockSymbolViewModel(x))
    );

    public override ObservableCollection<BlockSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class LineSymbolSelect : SymbolSelectBase<LineSymbolViewModel>
{
    public static readonly ObservableCollection<LineSymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolLines()
            .Select(x => new LineSymbolViewModel(x))
    );

    public override ObservableCollection<LineSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class PointSymbolSelect : SymbolSelectBase<PointSymbolViewModel>
{
    public static readonly ObservableCollection<PointSymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolPoints()
            .Select(x => new PointSymbolViewModel(x))
    );

    public override ObservableCollection<PointSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}