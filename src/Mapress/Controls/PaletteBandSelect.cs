using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class PaletteBandSelect : ComboBox
{
    public static readonly DirectProperty<PaletteBandSelect, PaletteViewModel> SelectedPaletteProperty =
        AvaloniaProperty.RegisterDirect<PaletteBandSelect, PaletteViewModel>(
            nameof(SelectedPalette),
            o => o.SelectedPalette,
            (o, v) => o.SelectedPalette = v);
    public static readonly DirectProperty<PaletteBandSelect, double> ValueProperty =
        AvaloniaProperty.RegisterDirect<PaletteBandSelect, double>(
            nameof(Value),
            o => o.Value,
            (o, v) => o.Value = v);

    protected override Type StyleKeyOverride => typeof(ComboBox);

    private List<RationalizeItemViewModel> _list;

    public PaletteViewModel SelectedPalette
    {
        get;
        set
        {
            SetAndRaise(SelectedPaletteProperty, ref field, value);
        }
    }
    public double Value
    {
        get;
        set
        {
            SetAndRaise(ValueProperty, ref field, value);
        }
    }

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        switch (change.Property.Name)
        {
            case nameof(SelectedItem):
                if (SelectedItem is RationalizeItemViewModel item)
                {
                    Value = item.Value;
                }
                else
                {
                    Value = change.OldValue is null ?
                        _list.First().Value :
                        (double)change.OldValue;
                }
                return;
            case nameof(SelectedPalette):
                _list = RationalizeItemViewModel.BuildListFromPalette(SelectedPalette.Data);

                ItemsSource = _list;
                SelectedItem = _list.First();
                return;
            case nameof(Value):
                MatchValue();
                return;
        }
    }

    private void MatchValue()
    {
        if (_list is List<RationalizeItemViewModel> list)
        {
            for (var i = 0; i < list.Count; i++)
            {
                var item = list[i];
                bool matched = (item.Min, item.Max) switch
                {
                    (null, null) => false,
                    (null, double n) => Value < n,
                    (double m, null) => Value >= m,
                    (double m, double n) => Value >= m && Value < n
                };
                if (matched)
                {
                    SelectedItem = item;
                    break;
                }
            }
        }
    }
}