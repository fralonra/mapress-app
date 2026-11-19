using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reactive.Linq;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum BandType
{
    Color
}

public abstract class PaletteItemViewModel : ViewModelBase
{
}

public sealed partial class PaletteBandViewModel : PaletteItemViewModel
{
    private static readonly BandType[] _types = [BandType.Color];
    public static BandType[] Types
    {
        get => _types;
    }

    [Reactive] private BandType _type = BandType.Color;
    [Reactive] private bool _isColor;

    [Reactive] private Avalonia.Media.Color _color;

    public PaletteBandViewModel(Band data)
    {
        if (data is Band.Color color)
        {
            Type = BandType.Color;
            Color = Utils.ToColor(color.V1);
        }

        this.WhenAnyValue(x => x.Type)
            .Subscribe(value =>
            {
                IsColor = value == BandType.Color;
            });
    }

    public bool IsEqual(Band other)
    {
        switch (Type)
        {
            case BandType.Color:
                if (other is Band.Color band)
                {
                    return band.V1.A == Color.A &&
                        band.V1.R == Color.R &&
                        band.V1.G == Color.G &&
                        band.V1.B == Color.B;
                }
                return false;
        }

        return false;
    }
}

public sealed partial class PaletteIsoLineViewModel : PaletteItemViewModel
{
    [Reactive] private bool _strokeEnabled;

    [Reactive] private double _value;
    [Reactive] private Avalonia.Media.Color _stroke;

    public PaletteIsoLineViewModel(IsoLine data)
    {
        Value = data.Value;

        if (data.Stroke is Backend.Color color)
        {
            Stroke = Utils.ToColor(color);
            StrokeEnabled = true;
        }
    }

    public bool IsEqual(IsoLine other)
    {
        if (other.Value != Value)
        {
            return false;
        }

        if (other.Stroke is Backend.Color stroke && Utils.ToColor(stroke) != Stroke)
        {
            return false;
        }

        return true;
    }
}

public partial class PaletteViewModel : ViewModelBase
{
    public PaletteModel Data { get; }
    public Guid Id { get; }

    public bool IsBuiltin => Data.IsBuiltin;

    private readonly ObservableCollection<PaletteItemViewModel> _items;
    public ReadOnlyObservableCollection<PaletteItemViewModel> Items { get; }

    [Reactive] private bool _hasUnsavedChanges = false;
    [Reactive] private string _name = string.Empty;

    public PaletteViewModel(Guid id)
    {
        Id = id;

        Data = PaletteService.Current.Get(id)!;

        Name = Data.Name;

        var bands = Data.Bands();
        var isos = Data.IsoLines();
        List<PaletteItemViewModel> items = [];
        for (var i = 0; i < bands.Length + isos.Length; i++)
        {
            if (i % 2 == 0)
            {
                var band = bands[i / 2];
                items.Add(new PaletteBandViewModel(band));
            }
            else
            {
                var iso = isos[(i - 1) / 2];
                items.Add(new PaletteIsoLineViewModel(iso));
            }
        }

        _items = new ObservableCollection<PaletteItemViewModel>(items);
        Items = new(_items);

        this.WhenAnyValue(x => x.Name)
            .Skip(1)
            .Subscribe(value => Data.Name = value);

        var namePipeline = Data
            .WhenAnyValue(x => x.Name)
            .Skip(1)
            .Subscribe(value =>
            {
                Name = value;
                HasUnsavedChanges = true;
            });
        var updatePipeline = Data
            .WhenAnyValue(x => x.UpdatedFlag)
            .Skip(1)
            .Subscribe(_ => HasUnsavedChanges = true);

        Disposables.Add(namePipeline);
        Disposables.Add(updatePipeline);
    }

    public void ApplyChanges()
    {
        if (HasChanged())
        {
            Data.Clear();
            for (var i = 0; i < Items.Count; i++)
            {
                var item = Items[i];
                if (item is PaletteIsoLineViewModel iso)
                {
                    Data.AddIsoLine(
                        iso.Value,
                        iso.Stroke is Avalonia.Media.Color color ? Utils.ToBackendColor(color) : null
                    );
                }
                else if (item is PaletteBandViewModel band)
                {
                    switch (band.Type)
                    {
                        case BandType.Color:
                            Data.SetBandColor((ulong)i / 2, Utils.ToBackendColor(band.Color));
                            break;
                        default:
                            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
                    }
                }
            }
        }
    }

    public void MarkChangesSaved()
    {
        HasUnsavedChanges = false;
    }

    private bool HasChanged()
    {
        var originalBands = Data.Bands();
        var originalIsos = Data.IsoLines();
        if (originalBands.Length + originalIsos.Length != Items.Count)
        {
            return true;
        }

        for (var i = 0; i < Items.Count; i++)
        {
            if (i % 2 == 0)
            {
                if (Items[i] is PaletteBandViewModel band)
                {
                    if (!band.IsEqual(originalBands[i / 2]))
                    {
                        return true;
                    }
                }
            }
            else
            {
                if (Items[i] is PaletteIsoLineViewModel iso)
                {
                    if (!iso.IsEqual(originalIsos[(i - 1) / 2]))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
