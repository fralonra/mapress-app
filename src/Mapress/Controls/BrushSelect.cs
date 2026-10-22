using System;
using System.Collections;
using System.Diagnostics;
using Avalonia.Controls;
using Mapress.Services;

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
        var brushes = BrushService.Current.List;
        ItemsSource = brushes;

        Trace.Assert(brushes.Count > 0, "No usable brushes found");
    }
}
