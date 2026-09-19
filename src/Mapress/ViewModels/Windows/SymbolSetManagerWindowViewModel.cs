using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolSetManagerWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _hasItemSelected;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<SymbolSetViewModel> _symbolSets;
    public ReadOnlyObservableCollection<SymbolSetViewModel> SymbolSets { get; }

    private readonly ObservableCollection<SymbolViewModel> _symbols = [];
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolSetViewModel? _selectedSymbolSet;

    public SymbolSetManagerWindowViewModel()
    {
        _symbolSets = new ObservableCollection<SymbolSetViewModel>(
            SymbolSetService.Current.List().Select(x => new SymbolSetViewModel(x.Key))
        );
        SymbolSets = new(_symbolSets);

        Trace.Assert(SymbolSets.Count > 0, "No usable symbol sets found");

        SelectedSymbolSet = SymbolSets.First();
        Symbols = new(_symbols);

        _hasItemSelected = this.WhenAnyValue(x => x.SelectedSymbolSet, (SymbolSetViewModel? value) => value is not null);

        this.WhenAnyValue(x => x.SelectedSymbolSet)
            .Subscribe(value =>
            {
                _symbols.Clear();
                if (value is null)
                {
                    return;
                }

                foreach (var symbol in value.Data.Symbols())
                {
                    _symbols.Add(ConstructSymbolViewModel(symbol));
                }
            });
    }

    private void AddSymbolViewModel(Symbol symbol)
    {
        if (SelectedSymbolSet is null)
        {
            return;
        }

        _symbols.Add(ConstructSymbolViewModel(symbol));
    }

    [ReactiveCommand]
    private async Task CloseAsync() => await CloseInteraction.Handle(Unit.Default);

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task DuplicateSymbolSetAsync()
    {
        // var id = SymbolSetService.Current.Duplicate(SelectedSymbolSet.Id);
        // var model = new SymbolSetViewModel(id);
        // _symbolSets.Add(model);
        // SelectedSymbolSet = model;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void EditSymbol(SymbolViewModel symbol)
    {
        var symbolEditor = new SymbolEditorWindow(symbol.SymbolSetId, symbol.SymbolId);
        LifetimeService.Current.OpenSubWindow(symbolEditor);
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolBlock()
    {
        var id = SelectedSymbolSet!.Data.TryNewBlock();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Block {id}");
        AddSymbolViewModel(symbol);
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolLine()
    {
        var id = SelectedSymbolSet!.Data.TryNewLine();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Line {id}");
        AddSymbolViewModel(symbol);
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolPoint()
    {
        var id = SelectedSymbolSet!.Data.TryNewPoint();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Point {id}");
        AddSymbolViewModel(symbol);
    }

    [ReactiveCommand]
    private async Task NewSymbolSetAsync()
    {
        var id = SymbolSetService.Current.New();
        var model = new SymbolSetViewModel(id);
        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSymbolAsync(SymbolViewModel symbol)
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this symbol: " + symbol.Desc + " ?");

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            SelectedSymbolSet!.Data.TryRemoveSymbol(symbol.SymbolId);
            _symbols.Remove(symbol);
        }
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void ReloadSymbolSet()
    {
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void SaveAsSymbolSet()
    {
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void SaveSymbolSet()
    {
    }

    private static SymbolViewModel ConstructSymbolViewModel(Symbol symbol)
    {
        if (symbol.IsBlock())
        {
            return new BlockSymbolViewModel(new BlockSymbolModel(symbol));
        }
        if (symbol.IsLine())
        {
            return new LineSymbolViewModel(new LineSymbolModel(symbol));
        }
        if (symbol.IsPoint())
        {
            return new PointSymbolViewModel(new PointSymbolModel(symbol));
        }
        throw new UnreachableException("THIS SHOULD NOT HAPPEN");
    }
}