using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class PointSymbolSelect : ComboBox
{
    public static readonly ObservableCollection<SymbolViewModel> Symbols = new(
        SymbolSetService.Current.SymbolPoints()
            .Select(x => new SymbolViewModel(x))
    );

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public PointSymbolSelect()
    {
        ItemsSource = new ReadOnlyObservableCollection<SymbolViewModel>(Symbols);

        Trace.Assert(Symbols.Count > 0, "No usable symbols found");
    }
}