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
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PaletteManagerWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canSave;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    private readonly ObservableCollection<PaletteViewModel> _palettes;
    public ReadOnlyObservableCollection<PaletteViewModel> Palettes { get; }

    private readonly ObservableCollection<PaletteItemViewModel> _items = [];
    public ReadOnlyObservableCollection<PaletteItemViewModel> Items { get; }

    [Reactive] private PaletteViewModel _selectedPalette;

    [Reactive] private bool _isSaving;

    public PaletteManagerWindowViewModel()
    {
        _palettes = new ObservableCollection<PaletteViewModel>(
            PaletteService.Current.List().Select(x => new PaletteViewModel(x.Key))
        );
        Palettes = new(_palettes);

        Trace.Assert(Palettes.Count > 0, "No usable palettes found");

        SelectedPalette = Palettes.First();
        Items = new(_items);

        _canSave = this.WhenAnyValue(
            x => x.IsSaving,
            isSaving => !isSaving);

        this.WhenAnyValue(x => x.SelectedPalette)
            .Subscribe(value =>
            {
                _items.Clear();
                foreach (var item in value.Items)
                {
                    _items.Add(item);
                }
            });
    }

    public bool HasUnsavedChanges()
    {
        foreach (var palette in Palettes)
        {
            palette.CheckDataChanges();
        }
        return Palettes.Any(x => x.HasUnsavedChanges);
    }

    public void SavePalettesToResources()
    {
        var updated = false;
        foreach (var palette in Palettes)
        {
            if (!palette.HasUnsavedChanges)
            {
                continue;
            }

            if (palette.HasUnsavedDataChanges)
            {
                palette.ApplyChanges();

                PaletteService.Current.MarkPaletteUpdated(palette.Id);
                updated = true;
            }

            if (palette.Data.FileUri is null)
            {
                var path = Path.Join(SettingService.PaletteFolder, $"{palette.Id}.yaml");
                palette.Data.FileUri = new Uri(path);
            }

            try
            {
                palette.Data.TrySave();

                palette.MarkChangesSaved();
            }
            catch (Exception ex)
            {
                NotificationService.Current.Error($"Failed to save palette to {palette.Data.FileUri.LocalPath}: {ex}");
            }
        }

        if (updated)
        {
            // TODO: redraw only when needed
            ChoreographyService.MarkDirtyCurrent();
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

        await clipboard.SetTextAsync(SelectedPalette.Id.ToString());

        // TODO: notification
    }

    [ReactiveCommand]
    private async Task DuplicatePaletteAsync()
    {
        var id = PaletteService.Current.Duplicate(SelectedPalette.Id);
        var model = new PaletteViewModel(id)
        {
            HasUnsavedDataChanges = true,
            HasUnsavedMetaChanges = true
        };

        _palettes.Add(model);
        SelectedPalette = model;
    }

    [ReactiveCommand]
    private async Task NewPaletteAsync()
    {
        var id = PaletteService.Current.New();
        var model = new PaletteViewModel(id)
        {
            HasUnsavedDataChanges = true,
            HasUnsavedMetaChanges = true
        };

        _palettes.Add(model);
        SelectedPalette = model;
    }

    [ReactiveCommand]
    private async Task RemovePaletteAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this palette from disk: {SelectedPalette.Name}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            if (SelectedPalette.Data.FileUri is Uri uri)
            {
                try
                {
                    File.Delete(uri.LocalPath);
                }
                catch (Exception)
                {
                }
            }

            var removedPalette = SelectedPalette;
            PaletteService.Current.Remove(removedPalette.Id);

            SelectedPalette = Palettes.First();
            _palettes.Remove(removedPalette);
        }
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private async Task SaveAsPaletteAsync()
    {
        IsSaving = true;
        await SavePaletteImpl(SelectedPalette, true);
        IsSaving = false;
    }

    private static async Task SavePaletteImpl(PaletteViewModel viewModel, bool save_as)
    {
        var palette = viewModel.Data;
        if (save_as || palette.ExternalFileUri is null)
        {
            var storage = LifetimeService.Current.GetStorageProvider();
            if (storage is null)
            {
                return;
            }

            var folder = await storage.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Palette",
                FileTypeChoices = [new FilePickerFileType("Mapress Palette") { Patterns = ["*.yaml"] }],
                SuggestedFileName = $"{palette.Id}",
                SuggestedStartLocation = folder,
            });

            if (file is null)
            {
                return;
            }
            palette.ExternalFileUri = file.Path;
        }

        if (palette.ExternalFileUri is null)
        {
            return;
        }

        try
        {
            palette.TrySaveAs();
            NotificationService.Current.Info($"Saved palette to {palette.ExternalFileUri.LocalPath}");

            viewModel.MarkChangesSaved();
        }
        catch (Exception ex)
        {
            NotificationService.Current.Error($"Failed to save palette to {palette.ExternalFileUri.LocalPath}: {ex}");
        }
    }
}