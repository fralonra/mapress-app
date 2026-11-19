using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolSetManagerWindowViewModel : ViewModelBase
{
    private IDisposable? _symbolSetPipeline;

    private bool _syncUI = true;

    private readonly IObservable<bool> _canSave;
    private readonly IObservable<bool> _hasItemSelected;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<SymbolSetViewModel> _symbolSets;
    public ReadOnlyObservableCollection<SymbolSetViewModel> SymbolSets { get; }

    private readonly ObservableCollection<SymbolViewModel> _symbols = [];
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; }

    [Reactive] private SymbolSetViewModel? _selectedSymbolSet;

    [Reactive] private bool _isSaving;

    public SymbolSetManagerWindowViewModel()
    {
        _symbolSets = new ObservableCollection<SymbolSetViewModel>(
            SymbolSetService.Current.List().Select(x => new SymbolSetViewModel(x.Key))
        );
        SymbolSets = new(_symbolSets);

        Trace.Assert(SymbolSets.Count > 0, "No usable symbol sets found");

        SelectedSymbolSet = SymbolSets.First();
        Symbols = new(_symbols);

        _canSave = this.WhenAnyValue(
            x => x.SelectedSymbolSet,
            x => x.IsSaving,
            (symbolSet, isSaving) => symbolSet is not null && !isSaving);
        _hasItemSelected = this.WhenAnyValue(x => x.SelectedSymbolSet, (SymbolSetViewModel? value) => value is not null);

        this.WhenAnyValue(x => x.SelectedSymbolSet)
            .Subscribe(value =>
            {
                _symbolSetPipeline?.Dispose();
                _symbolSetPipeline = null;
                _symbols.Clear();

                if (value is null)
                {
                    return;
                }

                foreach (var symbol in value.Data.Symbols())
                {
                    _symbols.Add(ConstructSymbolViewModel(symbol));
                }

                _symbolSetPipeline = value
                    .WhenAnyValue(x => x.Data.SymbolsUpdatedFlag)
                    .Subscribe(_ =>
                    {
                        if (!_syncUI || SelectedSymbolSet is null)
                        {
                            return;
                        }

                        _symbols.Clear();
                        foreach (var symbol in SelectedSymbolSet.Data.Symbols())
                        {
                            _symbols.Add(ConstructSymbolViewModel(symbol));
                        }
                    });
            });
    }

    public override void Dispose()
    {
        base.Dispose();

        _symbolSetPipeline?.Dispose();
    }

    public bool HasUnsavedChanges()
    {
        return SymbolSets.Any(x => x.HasUnsavedChanges);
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
    private async Task CopyIdAsync()
    {
        var clipboard = LifetimeService.Current.GetClipboard();
        if (clipboard is null)
        {
            return;
        }

        await clipboard.SetTextAsync(SelectedSymbolSet!.Id.ToString());

        // TODO: notification
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task DuplicateSymbolSetAsync()
    {
        var id = SymbolSetService.Current.Duplicate(SelectedSymbolSet!.Id);
        var model = new SymbolSetViewModel(id);
        model.HasUnsavedChanges = true;

        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void EditSymbol(SymbolViewModel symbol)
    {
        LifetimeService.Current.OpenSubWindow(
            $"{nameof(SymbolEditorWindow)}-{symbol.SymbolSetId}-{symbol.SymbolId}",
            () => new SymbolEditorWindow(symbol.Data.Data)
        );
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolBlock()
    {
        _syncUI = false;

        var id = SelectedSymbolSet!.Data.TryNewBlock();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Block {id}");
        AddSymbolViewModel(symbol);

        _syncUI = true;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolLine()
    {
        _syncUI = false;

        var id = SelectedSymbolSet!.Data.TryNewLine();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Line {id}");
        AddSymbolViewModel(symbol);

        _syncUI = true;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void NewSymbolPoint()
    {
        _syncUI = false;

        var id = SelectedSymbolSet!.Data.TryNewPoint();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Point {id}");
        AddSymbolViewModel(symbol);

        _syncUI = true;
    }

    [ReactiveCommand]
    private async Task NewSymbolSetAsync()
    {
        var id = SymbolSetService.Current.New();
        var model = new SymbolSetViewModel(id);
        model.HasUnsavedChanges = true;

        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSymbolAsync(SymbolViewModel symbol)
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this symbol: {symbol.Desc}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            _syncUI = false;

            SelectedSymbolSet!.Data.TryRemoveSymbol(symbol.SymbolId);
            _symbols.Remove(symbol);

            _syncUI = true;
        }
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void ReloadSymbolSet()
    {
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSymbolSetAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this symbol set from disk: {SelectedSymbolSet!.Name}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            if (SelectedSymbolSet!.Data.FileUri is Uri uri)
            {
                try
                {
                    File.Delete(uri.LocalPath);
                }
                catch (System.Exception)
                {
                }
            }

            SymbolSetService.Current.Remove(SelectedSymbolSet!.Id);
            _symbolSets.Remove(SelectedSymbolSet);

            SelectedSymbolSet = SymbolSets.First();
        }
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private async Task SaveAsSymbolSetAsync()
    {
        IsSaving = true;
        await SaveSymbolSetImpl(SelectedSymbolSet!, true);
        IsSaving = false;
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private async Task SaveSymbolSetAsync()
    {
        IsSaving = true;
        await SaveSymbolSetImpl(SelectedSymbolSet!, false);
        IsSaving = false;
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

    private static async Task SaveSymbolSetImpl(SymbolSetViewModel viewModel, bool save_as)
    {
        var symbolSet = viewModel.Data;
        if (save_as || symbolSet.FileUri is null)
        {
            var storage = LifetimeService.Current.GetStorageProvider();
            if (storage is null)
            {
                return;
            }

            var folder = await storage.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Symbol Set",
                FileTypeChoices = [new FilePickerFileType("Mapress Symbol Set") { Patterns = ["*.yaml"] }],
                SuggestedFileName = $"{symbolSet.Id}",
                SuggestedStartLocation = folder,
            });

            if (file is null)
            {
                return;
            }
            symbolSet.FileUri = file.Path;
        }

        if (symbolSet.FileUri is null)
        {
            return;
        }

        try
        {
            symbolSet.TrySave();
            NotificationService.Info($"Saved symbol set to {symbolSet.FileUri.LocalPath}");

            viewModel.MarkChangesSaved();
        }
        catch (System.Exception ex)
        {
            NotificationService.Error($"Failed to save symbol set to {symbolSet.FileUri.LocalPath}: {ex}");
        }
    }
}