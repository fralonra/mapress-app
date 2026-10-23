using System;
using Avalonia;
using Avalonia.Controls;

namespace Mapress.UIKit.Controls;

public sealed class SafeNumericUpDown : NumericUpDown
{
    protected override Type StyleKeyOverride => typeof(NumericUpDown);

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == ValueProperty && Value is null)
        {
            Value = change.OldValue is null ? 0 : (decimal)change.OldValue;
        }
    }
}
