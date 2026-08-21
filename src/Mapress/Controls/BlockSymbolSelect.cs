using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class BlockSymbolSelect : ComboBox
{
    public static readonly ObservableCollection<SymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolBlocks()
            .Select(x => new SymbolViewModel(x))
    );

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public BlockSymbolSelect()
    {
        ItemsSource = new ReadOnlyObservableCollection<SymbolViewModel>(Symbols);

        Trace.Assert(Symbols.Count > 0, "No usable symbols found");
    }
}