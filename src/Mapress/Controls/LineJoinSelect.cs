using System;
using System.Collections;
using Avalonia.Controls;

namespace Mapress.Controls;

public sealed class LineJoinSelect : ComboBox
{
    public enum LineJoin
    {
        Bevel,
        Miter,
        Round
    }

    private static readonly LineJoin[] _values = [
        LineJoin.Bevel,
        LineJoin.Miter,
        LineJoin.Round
    ];

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public LineJoinSelect()
    {
        base.ItemsSource = _values;
    }
}