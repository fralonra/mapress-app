using System;
using System.Collections;
using Avalonia.Controls;
using Mapress.Backend;

namespace Mapress.Controls;

public sealed class PatternExtendRuleSelect : ComboBox
{
    private static readonly PatternExtendRule[] _values = [
        PatternExtendRule.Repeat,
        PatternExtendRule.Static,
    ];

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public PatternExtendRuleSelect()
    {
        base.ItemsSource = _values;
    }
}