using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using Avalonia.Media;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PaletteViewModel : ViewModelBase
{
    public PaletteModel Data { get; }

    public Guid Id { get; }

    private readonly ObservableCollection<PaletteStopViewModel> _stops;
    public ReadOnlyObservableCollection<PaletteStopViewModel> Stops { get; }

    [Reactive] private string _name = string.Empty;

    public PaletteViewModel(Guid id)
    {
        Id = id;

        Data = PaletteService.Current.Get(id)!;

        Name = Data.Name;

        _stops = new ObservableCollection<PaletteStopViewModel>(
            Data.Stops().Select(x => new PaletteStopViewModel(new(x)))
        );
        Stops = new(_stops);

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => Data.Name = value);

        var namePipeline = Data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        this.WhenActivated(d => namePipeline.DisposeWith(d));
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TryApplyChanges()
    {
        if (HasChanged())
        {
            Data.ClearStops();
            foreach (var stop in Stops)
            {
                Data.AddStopColor(
                    stop.Max,
                    Utils.ToBackendColor(stop.Color),
                    stop.Border is Color color ? Utils.ToBackendColor(color) : null
                );
            }
        }
    }

    private bool HasChanged()
    {
        var originalStops = Data.Stops();
        if (originalStops.Length != Stops.Count)
        {
            return true;
        }

        for (var i = 0; i < Stops.Count; i++)
        {
            var originalStop = originalStops[i];
            var stop = Stops[i];
            if (originalStop.GetColor() != Utils.ToBackendColor(stop.Color) ||
                originalStop.GetMax() != stop.Max
            )
            {
                return true;
            }

            var originalBorder = originalStop.GetBorder();
            var border = stop.Border;
            if (originalBorder is not null && border is Color borderColor)
            {
                if (originalBorder != Utils.ToBackendColor(borderColor))
                {
                    return true;
                }
                continue;
            }

            if (originalBorder is null && border is null)
            {
                continue;
            }

            return true;
        }

        return false;
    }
}

public partial class PaletteStopViewModel : ViewModelBase
{
    [Reactive] private Color? _border;
    [Reactive] private Color _color;
    [Reactive] private double _max;

    public PaletteStopViewModel(PaletteStopModel data)
    {
        var border = data.Border;
        Border = border is null ? null : Utils.ToColor(border);
        Color = Utils.ToColor(data.Color);
        Max = data.Max;
    }
}