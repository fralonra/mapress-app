using System;
using Avalonia;
using Avalonia.Controls;
using Material.Icons;
using Material.Icons.Avalonia;

namespace Mapress.UIKit.Controls;

public class PaddedMenuItem : MenuItem
{
    private readonly MaterialIcon _checkedIcon = new()
    {
        Kind = MaterialIconKind.Check,
        Width = 16,
        Height = 16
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