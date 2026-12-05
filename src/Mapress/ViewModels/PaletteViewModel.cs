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
    public static BandType[] Types => _types;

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
    [Reactive] private Avalonia.Media.Color? _stroke;

    public PaletteIsoLineViewModel(IsoLine data)
    {
        Value = data.Value;

        if (data.Stroke is Backend.Color color)
        {
            Stroke = Utils.ToColor(color);
            StrokeEnabled = true;
        }

        this.WhenAnyValue(x => x.StrokeEnabled)
            .Subscribe(value =>
            {
                if (value)
                {
                    Stroke ??= new Avalonia.Media.Color(255, 0, 0, 0);
                }
                else
                {
                    Stroke = null;
                }
            });
    }

    public bool IsEqual(IsoLine other)
    {
        if (other.Value != Value)
        {
            return false;
        }

        bool colorMatched = (other.Stroke, Stroke) switch
        {
            (null, null) => true,
            (null, Avalonia.Media.Color n) => false,
            (Backend.Color m, null) => false,
            (Backend.Color m, Avalonia.Media.Color n) => m.R == n.R && m.G == n.G && m.B == n.B && m.A == n.A
        };
        if (!colorMatched)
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

    public bool HasUnsavedChanges => HasUnsavedDataChanges || HasUnsavedMetaChanges;
    public bool HasUnsavedDataChanges;
    public bool HasUnsavedMetaChanges;

    private readonly ObservableCollection<PaletteItemViewModel> _items;
    public ReadOnlyObservableCollection<PaletteItemViewModel> Items { get; }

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
                HasUnsavedMetaChanges = true;
            });
        var updatePipeline = Data
            .WhenAnyValue(x => x.UpdatedFlag)
            .Skip(1)
            .Subscribe(_ => HasUnsavedMetaChanges = true);

        Disposables.Add(namePipeline);
        Disposables.Add(updatePipeline);
    }

    public void ApplyChanges()
    {
        // MUST invoke CheckDataChanges before calling this
        if (!HasUnsavedDataChanges)
        {
            return;
        }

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

    public void CheckDataChanges()
    {
        var originalBands = Data.Bands();
        var originalIsos = Data.IsoLines();
        if (originalBands.Length + originalIsos.Length != Items.Count)
        {
            HasUnsavedDataChanges = true;
            return;
        }

        for (var i = 0; i < Items.Count; i++)
        {
            if (i % 2 == 0)
            {
                if (Items[i] is PaletteBandViewModel band)
                {
                    if (!band.IsEqual(originalBands[i / 2]))
                    {
                        HasUnsavedDataChanges = true;
                        return;
                    }
                }
            }
            else
            {
                if (Items[i] is PaletteIsoLineViewModel iso)
                {
                    if (!iso.IsEqual(originalIsos[(i - 1) / 2]))
                    {
                        HasUnsavedDataChanges = true;
                        return;
                    }
                }
            }
        }

        return;
    }

    public void MarkChangesSaved()
    {
        HasUnsavedDataChanges = false;
        HasUnsavedMetaChanges = false;
    }
}
