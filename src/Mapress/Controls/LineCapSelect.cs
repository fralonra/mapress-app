using System;
using System.Collections;
using Avalonia.Controls;
using Mapress.Backend;

namespace Mapress.Controls;

public sealed class LineCapSelect : ComboBox
{
    private static readonly LineCap[] _values = [
        LineCap.Butt,
        LineCap.Round,
        LineCap.Square
    ];

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public LineCapSelect()
    {
        base.ItemsSource = _values;
    }
}