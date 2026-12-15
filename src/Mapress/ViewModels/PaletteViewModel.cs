using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    public bool HasUnsavedChanges;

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
                items.Add(CreateBandViewModel(band));
            }
            else
            {
                var iso = isos[(i - 1) / 2];
                items.Add(CreateIsoLineViewModel(iso));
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

    public void AddIso(PaletteBandViewModel item)
    {
        var index = Items.IndexOf(item);

        double value;
        if (index == 0)
        {
            value = Items.Count > 1 ?
                ((PaletteIsoLineViewModel)Items[1]).Value - 1 :
                0;
        }
        else if (index == Items.Count - 1)
        {
            value = ((PaletteIsoLineViewModel)Items[index - 1]).Value + 1;
        }
        else
        {
            value = (((PaletteIsoLineViewModel)Items[index - 1]).Value +
                ((PaletteIsoLineViewModel)Items[index + 1]).Value) * 0.5;
        }

        var color = Utils.ToBackendColor(((PaletteBandViewModel)Items[index]).Color);

        Data.AddIsoLine(value, null);
        Data.SetBandColor((ulong)index / 2, color);

        var bandItem = CreateBandViewModel(new Band.Color(color));
        _items.Insert(index + 1, bandItem);

        var isoItem = CreateIsoLineViewModel(new IsoLine(value, null));
        _items.Insert(index + 1, isoItem);
    }

    public PaletteBandViewModel CreateBandViewModel(Band band)
    {
        var viewModel = new PaletteBandViewModel(band);

        viewModel.WhenAnyValue(x => x.Color)
            .Skip(1)
            .Subscribe(value =>
            {
                var index = Items.IndexOf(viewModel) / 2;
                Data.SetBandColor((ulong)index, Utils.ToBackendColor(value));
            });

        return viewModel;
    }

    public PaletteIsoLineViewModel CreateIsoLineViewModel(IsoLine iso)
    {
        var viewModel = new PaletteIsoLineViewModel(iso);

        viewModel.WhenAnyValue(x => x.Stroke)
            .Skip(1)
            .Subscribe(value =>
            {
                var index = (Items.IndexOf(viewModel) - 1) / 2;
                if (viewModel.StrokeEnabled && value is Avalonia.Media.Color color)
                {
                    Data.SetIsoStroke((ulong)index, Utils.ToBackendColor(color));
                }
                else
                {
                    Data.SetIsoStroke((ulong)index, null);
                }
            });
        viewModel.WhenAnyValue(x => x.Value)
            .Skip(1)
            .Subscribe(value =>
            {
                var index = Items.IndexOf(viewModel);

                PaletteIsoLineViewModel? prevIso = null;
                PaletteIsoLineViewModel? nextIso = null;
                if (index > 1 &&
                    Items.ElementAtOrDefault(index - 2) is PaletteIsoLineViewModel pIso)
                {
                    prevIso = pIso;
                }
                if (index < Items.Count - 2 &&
                    Items.ElementAtOrDefault(index + 2) is PaletteIsoLineViewModel nIso)
                {
                    nextIso = nIso;
                }

                double v = (prevIso, nextIso) switch
                {
                    (null, null) => value,
                    (null, PaletteIsoLineViewModel n) => value >= n.Value ? n.Value - 1 : value,
                    (PaletteIsoLineViewModel p, null) => value <= p.Value ? p.Value + 1 : value,
                    (PaletteIsoLineViewModel p, PaletteIsoLineViewModel n)
                        when value >= n.Value || value <= p.Value => (n.Value + p.Value) * 0.5,
                    (PaletteIsoLineViewModel p, PaletteIsoLineViewModel n) => value
                };
                viewModel.Value = v;

                Data.SetIsoValue((ulong)(index - 1) / 2, v);
            });

        return viewModel;
    }

    public void MarkChangesSaved()
    {
        HasUnsavedChanges = false;
    }

    public void RemoveIso(PaletteIsoLineViewModel item)
    {
        var index = Items.IndexOf(item);

        Data.RemoveIsoLine((ulong)(index - 1) / 2);

        _items.RemoveAt(index);
        _items.RemoveAt(index);
    }
}
