using System;
using System.Collections;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Controls;

public sealed class PaletteBandSelect : ComboBox, IPaletteItemChangedNotify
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
            (o, v) => o.Value = v,
            defaultBindingMode: BindingMode.TwoWay);

    protected override Type StyleKeyOverride => typeof(ComboBox);

    private RationalizeItemViewModel[] _list;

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

    public PaletteBandSelect()
    {
        PaletteService.Current.RegisterPaletteItemWatcher(this);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        PaletteService.Current.UnRegisterPaletteItemWatcher(this);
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
                return;
            case nameof(SelectedPalette):
                _list = [.. RationalizeItemViewModel.BuildListFromPalette(SelectedPalette.Data)];

                ItemsSource = _list;
                SelectedItem = _list.First();
                return;
            case nameof(Value):
                MatchValue();
                return;
        }
    }

    public void OnPaletteItemChanged(Guid id)
    {
        if (id == SelectedPalette.Id)
        {
            _list = [.. RationalizeItemViewModel.BuildListFromPalette(SelectedPalette.Data)];

            ItemsSource = _list;
            MatchValue();
        }
    }

    private void MatchValue()
    {
        for (var i = 0; i < _list.Length; i++)
        {
            var item = _list[i];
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