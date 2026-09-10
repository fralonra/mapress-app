using System;
using Avalonia;
using Avalonia.Controls;

namespace Mapress.UIKit.Controls;

public sealed class SafeNumericUpDown : NumericUpDown
{
    protected override Type StyleKeyOverride => typeof(NumericUpDown);

    private decimal _lastValidValue;

    public SafeNumericUpDown()
    {
        this.GetObservable(ValueProperty).Subscribe(OnValueChanged);
    }

    private void OnValueChanged(decimal? value)
    {
        if (value is null)
        {
            Value = _lastValidValue;
            return;
        }

        _lastValidValue = (decimal)value;
    }
}
