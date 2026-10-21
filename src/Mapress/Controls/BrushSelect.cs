using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class BrushSelect : ComboBox
{
    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public BrushSelect()
    {
        var brushes = BrushService.Current.List()
            .Select(x => new BrushViewModel(x.Value))
            .ToArray();
        ItemsSource = brushes;

        Trace.Assert(brushes.Length > 0, "No usable brushes found");

        if (brushes.Length > 0)
        {
            SelectedIndex = 0;
        }
    }
}
