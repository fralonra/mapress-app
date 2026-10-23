using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace Mapress.UIKit.Controls;

public class PaddedMenuItem : MenuItem
{
    private readonly Path _checkedIcon = new()
    {
        Data = StreamGeometry.Parse("M0,7 L3,11 L12,3"),
        Stroke = new SolidColorBrush(Colors.Black),
        StrokeThickness = 2,
        Width = 12,
        Height = 12
    };
    private object? _uncheckedIcon;

    static PaddedMenuItem()
    {
        ToggleTypeProperty.OverrideMetadata<PaddedMenuItem>(
            new StyledPropertyMetadata<MenuItemToggleType>(
                defaultValue: MenuItemToggleType.None,
                coerce: (sender, value) => MenuItemToggleType.None
            )
        );
    }

    public PaddedMenuItem()
    {
        _uncheckedIcon = Icon;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        switch (change.Property.Name)
        {
            case nameof(Icon):
                if (_uncheckedIcon != Icon && _checkedIcon != Icon)
                {
                    _uncheckedIcon = Icon;
                    UpdateCheckedIcon();
                }
                return;
            case nameof(IsChecked):
                UpdateCheckedIcon();
                return;
            case nameof(ToggleType):
                throw new NotSupportedException("[ToggleTypeProperty] cannot be set on control [PaddedMenuItem]");
        }
    }

    private void UpdateCheckedIcon()
    {
        SetCurrentValue(
            IconProperty,
            IsChecked ? _checkedIcon : _uncheckedIcon
        );
    }
}