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

public partial class SymbolSetManagerWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _hasItemSelected;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<SymbolSetViewModel> _symbolSets;
    public ReadOnlyObservableCollection<SymbolSetViewModel> SymbolSets { get; }

    private readonly ObservableCollection<SymbolViewModel> _symbols = [];
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolSetViewModel _selectedSymbolSet;

    public SymbolSetManagerWindowViewModel()
    {
        _symbolSets = new ObservableCollection<SymbolSetViewModel>(
            SymbolSetService.Current.List().Select(x => new SymbolSetViewModel(x.Key))
        );
        SymbolSets = new(_symbolSets);

        Trace.Assert(SymbolSets.Count > 0, "No usable symbol sets found");

        SelectedSymbolSet = SymbolSets.First();
        Symbols = new(_symbols);

        _hasItemSelected = this.WhenAnyValue(x => x.SelectedSymbolSet, (SymbolSetViewModel? value) => value != null);

        this.WhenAnyValue(x => x.SelectedSymbolSet)
            .Subscribe(value =>
            {
                _symbols.Clear();
                foreach (var symbol in value.Symbols)
                {
                    _symbols.Add(symbol);
                }
            });
    }

    [ReactiveCommand]
    private async Task CloseAsync() => await CloseInteraction.Handle(Unit.Default);

    // [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    // private async Task DuplicateSymbolSetAsync()
    // {
    //     var id = SymbolSetService.Current.Duplicate(SelectedSymbolSet.Id);
    //     var model = new SymbolSetViewModel(id);
    //     _symbolSets.Add(model);
    //     SelectedSymbolSet = model;
    // }

    [ReactiveCommand]
    private async Task NewSymbolSetAsync()
    {
        var id = SymbolSetService.Current.New();
        var model = new SymbolSetViewModel(id);
        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }
}