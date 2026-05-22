using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Windows;

public partial class PaletteManagerWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _hasItemSelected;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<PaletteViewModel> _palettes;
    public ReadOnlyObservableCollection<PaletteViewModel> Palettes { get; }

    private readonly ObservableCollection<PaletteStopViewModel> _stops = [];
    public ReadOnlyObservableCollection<PaletteStopViewModel> Stops { get; }

    [Reactive] private PaletteViewModel _selectedPalette;

    public PaletteManagerWindowViewModel()
    {
        _palettes = new ObservableCollection<PaletteViewModel>(
            PaletteService.Current.List().Select(x => new PaletteViewModel(x.Key))
        );
        Palettes = new(_palettes);

        Trace.Assert(Palettes.Count > 0, "No usable palettes found");

        SelectedPalette = Palettes.First();
        Stops = new(_stops);

        _hasItemSelected = this.WhenAnyValue(x => x.SelectedPalette, (PaletteViewModel? value) => value is not null);

        this.WhenAnyValue(x => x.SelectedPalette)
            .Subscribe(value =>
            {
                _stops.Clear();
                foreach (var stop in value.Stops)
                {
                    _stops.Add(stop);
                }
            });
    }

    [ReactiveCommand]
    private async Task CloseAsync() => await CloseInteraction.Handle(Unit.Default);

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task DuplicatePaletteAsync()
    {
        var id = PaletteService.Current.Duplicate(SelectedPalette.Id);
        var model = new PaletteViewModel(id);
        _palettes.Add(model);
        SelectedPalette = model;
    }

    [ReactiveCommand]
    private async Task NewPaletteAsync()
    {
        var id = PaletteService.Current.New();
        var model = new PaletteViewModel(id);
        _palettes.Add(model);
        SelectedPalette = model;
    }
}