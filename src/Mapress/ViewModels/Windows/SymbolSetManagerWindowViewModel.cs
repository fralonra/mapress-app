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
    private readonly IObservable<bool> _canSave;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<SymbolSetViewModel> _symbolSets;
    public ReadOnlyObservableCollection<SymbolSetViewModel> SymbolSets { get; }

    [Reactive] private SymbolViewModel? _selectedSymbol;
    [Reactive] private SymbolSetViewModel _selectedSymbolSet;
    [Reactive] private ReadOnlyObservableCollection<SymbolViewModel> _symbols;

    [Reactive] private bool _isSaving;

    public SymbolSetManagerWindowViewModel()
    {
        _symbolSets = new ObservableCollection<SymbolSetViewModel>(
            SymbolSetService.Current.List().Select(x => new SymbolSetViewModel(x.Key))
        );
        SymbolSets = new(_symbolSets);

        Trace.Assert(SymbolSets.Count > 0, "No usable symbol sets found");

        SelectedSymbolSet = SymbolSets.First();

        _canSave = this.WhenAnyValue(
            x => x.IsSaving,
            isSaving => !isSaving);

        this.WhenAnyValue(x => x.SelectedSymbolSet)
            .Subscribe(value =>
            {
                _symbolSetPipeline?.Dispose();
                _symbolSetPipeline = null;

                var symbols = SymbolSetService.Current.GetSymbols(value.Id);
                Symbols = new ReadOnlyObservableCollection<SymbolViewModel>(symbols);

                SelectedSymbol = null;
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

    public void SaveSymbolSetsToResources()
    {
        foreach (var symbolSet in SymbolSets)
        {
            if (!symbolSet.HasUnsavedChanges)
            {
                continue;
            }

            if (symbolSet.Data.FileUri is null)
            {
                var path = Path.Join(SettingService.SymbolSetFolder, $"{symbolSet.Id}.yaml");
                symbolSet.Data.FileUri = new Uri(path);
            }

            try
            {
                symbolSet.Data.TrySave();

                symbolSet.MarkChangesSaved();
            }
            catch (System.Exception ex)
            {
                NotificationService.Current.Error($"Failed to save symbol set to {symbolSet.Data.FileUri.LocalPath}: {ex}");
            }
        }
    }

    [ReactiveCommand]
    private async Task CloseAsync() => await CloseInteraction.Handle(Unit.Default);

    [ReactiveCommand]
    private async Task CopyIdAsync()
    {
        var clipboard = LifetimeService.Current.GetClipboard();
        if (clipboard is null)
        {
            return;
        }

        await clipboard.SetTextAsync(SelectedSymbolSet.Id.ToString());

        // TODO: notification
    }

    [ReactiveCommand]
    private void DuplicateSymbol(SymbolViewModel origin)
    {
        Symbol symbol;
        try
        {
            symbol = SelectedSymbolSet.Data.TryDuplicateSymbol(origin.Data.Data);
        }
        catch (System.Exception ex)
        {
            NotificationService.Current.Error($"Failed to duplicate symbol: {ex}");
            return;
        }

        SymbolViewModel viewModel;
        if (symbol.IsBlock())
        {
            viewModel = new BlockSymbolViewModel(new BlockSymbolModel(symbol));
        }
        else if (symbol.IsLine())
        {
            viewModel = new LineSymbolViewModel(new LineSymbolModel(symbol));
        }
        else if (symbol.IsPoint())
        {
            viewModel = new PointSymbolViewModel(new PointSymbolModel(symbol));
        }
        else
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }
        SymbolSetService.Current.AddViewModel(SelectedSymbolSet.Id, viewModel);

        SelectedSymbol = viewModel;
    }

    [ReactiveCommand]
    private void DuplicateSymbolSet()
    {
        var id = SymbolSetService.Current.Duplicate(SelectedSymbolSet.Id);
        var model = new SymbolSetViewModel(id)
        {
            HasUnsavedChanges = true
        };

        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }

    [ReactiveCommand]
    private void EditSymbol(SymbolViewModel symbol)
    {
        LifetimeService.Current.OpenSubWindow(
            $"{nameof(SymbolEditorWindow)}-{symbol.SymbolSetId}-{symbol.SymbolId}",
            () => new SymbolEditorWindow(symbol.Data.Data)
        );
    }

    [ReactiveCommand]
    private void NewSymbolBlock()
    {
        var id = SelectedSymbolSet.Data.TryNewBlock();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Block {id}");

        var viewModel = new BlockSymbolViewModel(new BlockSymbolModel(symbol));
        viewModel.AddElement();
        SymbolSetService.Current.AddViewModel(SelectedSymbolSet.Id, viewModel);

        SelectedSymbol = viewModel;
    }

    [ReactiveCommand]
    private void NewSymbolLine()
    {
        var id = SelectedSymbolSet.Data.TryNewLine();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Line {id}");

        var viewModel = new LineSymbolViewModel(new LineSymbolModel(symbol));
        viewModel.AddElement();
        SymbolSetService.Current.AddViewModel(SelectedSymbolSet.Id, viewModel);

        SelectedSymbol = viewModel;
    }

    [ReactiveCommand]
    private void NewSymbolPoint()
    {
        var id = SelectedSymbolSet.Data.TryNewPoint();
        var symbol = SelectedSymbolSet.Data.GetSymbol(id)!;
        symbol.SetDesc($"Point {id}");

        var viewModel = new PointSymbolViewModel(new PointSymbolModel(symbol));
        viewModel.AddElement();
        SymbolSetService.Current.AddViewModel(SelectedSymbolSet.Id, viewModel);

        SelectedSymbol = viewModel;
    }

    [ReactiveCommand]
    private async Task NewSymbolSetAsync()
    {
        var id = SymbolSetService.Current.New();
        var model = new SymbolSetViewModel(id)
        {
            HasUnsavedChanges = true
        };

        _symbolSets.Add(model);
        SelectedSymbolSet = model;
    }

    [ReactiveCommand]
    private async Task RemoveSymbolAsync(SymbolViewModel symbol)
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this symbol: {symbol.Desc}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            SelectedSymbolSet.Data.TryRemoveSymbol(symbol.SymbolId);

            SymbolSetService.Current.RemoveViewModel(SelectedSymbolSet.Id, symbol);

            if (SelectedSymbol == symbol)
            {
                SelectedSymbol = null;
            }
        }
    }

    [ReactiveCommand]
    private async Task RemoveSymbolSetAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this symbol set from disk: {SelectedSymbolSet.Name}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            if (SelectedSymbolSet.Data.FileUri is Uri uri)
            {
                try
                {
                    File.Delete(uri.LocalPath);
                }
                catch (System.Exception)
                {
                }
            }

            var removedSymbolSet = SelectedSymbolSet;
            SymbolSetService.Current.Remove(removedSymbolSet.Id);

            SelectedSymbolSet = SymbolSets.First();
            _symbolSets.Remove(removedSymbolSet);

        }
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private async Task SaveAsSymbolSetAsync()
    {
        IsSaving = true;
        await SaveSymbolSetImpl(SelectedSymbolSet, true);
        IsSaving = false;
    }

    private static async Task SaveSymbolSetImpl(SymbolSetViewModel viewModel, bool save_as)
    {
        var symbolSet = viewModel.Data;
        if (save_as || symbolSet.ExternalFileUri is null)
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
            symbolSet.ExternalFileUri = file.Path;
        }

        if (symbolSet.ExternalFileUri is null)
        {
            return;
        }

        try
        {
            symbolSet.TrySaveAs();
            NotificationService.Current.Info($"Saved symbol set to {symbolSet.ExternalFileUri.LocalPath}");

            viewModel.MarkChangesSaved();
        }
        catch (System.Exception ex)
        {
            NotificationService.Current.Error($"Failed to save symbol set to {symbolSet.ExternalFileUri.LocalPath}: {ex}");
        }
    }
}