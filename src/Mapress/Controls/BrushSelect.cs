using System;
using System.Collections;
using System.Diagnostics;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class BrushSelect : ComboBox
{
    public static BrushViewModel? LastBrush { get; set; }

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
