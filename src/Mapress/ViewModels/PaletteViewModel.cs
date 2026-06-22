using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using Avalonia.Media;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PaletteViewModel : ViewModelBase
{
    private readonly PaletteModel _data;

    public Guid Id { get; }

    private readonly ObservableCollection<PaletteStopViewModel> _stops;
    public ReadOnlyObservableCollection<PaletteStopViewModel> Stops { get; private set; }

    [Reactive] private string _name = string.Empty;

    public PaletteViewModel(Guid id)
    {
        Id = id;

        _data = PaletteService.Current.Get(id)!;

        Name = _data.Name;

        _stops = new ObservableCollection<PaletteStopViewModel>(
            _data.Stops().Select(x => new PaletteStopViewModel(x))
        );
        Stops = new(_stops);

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);
        this.WhenAnyValue(x => x._stops)
            .Subscribe(value => Stops = new(value));

        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        this.WhenActivated(d => namePipeline.DisposeWith(d));
    }
}

public partial class PaletteStopViewModel : ViewModelBase
{
    private readonly PaletteStopModel _data;

    [Reactive] private Color? _border;
    [Reactive] private Color _color;
    [Reactive] private double _max;

    public PaletteStopViewModel(PaletteStopModel data)
    {
        _data = data;

        var border = _data.Border;
        Border = border is null ? null : ToColor(border);
        // TODO
        Color = ToColor(_data.Color);
        Max = _data.Max;

        // this.WhenAnyValue(x => x.Border)
        //     .Subscribe(value => _data.Border = value is null ? null : ToBackendColor((Color)value));
        // this.WhenAnyValue(x => x.Color)
        //     .Subscribe(value => _data.Color = ToBackendColor(value));
        // this.WhenAnyValue(x => x.Max)
        //     .Subscribe(value => _data.Max = value);

        var borderPipeline = _data
            .WhenAnyValue(x => x.Border)
            .Subscribe(value => Border = border is null ? null : ToColor(border));
        var colorPipeline = _data
            .WhenAnyValue(x => x.Color)
            // TODO
            .Subscribe(value => Color = ToColor(value));
        var maxPipeline = _data
            .WhenAnyValue(x => x.Max)
            .Subscribe(value => Max = value);
        this.WhenActivated(d =>
        {
            borderPipeline.DisposeWith(d);
            colorPipeline.DisposeWith(d);
            maxPipeline.DisposeWith(d);
        });
    }

    public static Backend.Color ToBackendColor(Color color)
    {
        return new Backend.Color(color.R, color.G, color.B, color.A);
    }

    private static Color ToColor(Backend.Color color)
    {
        return new Color(color.a, color.r, color.g, color.b);
    }
}