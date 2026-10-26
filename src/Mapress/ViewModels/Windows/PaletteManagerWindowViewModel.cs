using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PaletteManagerWindowViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canSave;
    private readonly IObservable<bool> _hasItemSelected;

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
            x => x.SelectedPalette,
            x => x.IsSaving,
            (palette, isSaving) => palette is not null && !isSaving);
        _hasItemSelected = this.WhenAnyValue(x => x.SelectedPalette, (PaletteViewModel? value) => value is not null);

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

        await clipboard.SetTextAsync(SelectedPalette.Id.ToString());

        // TODO: notification
    }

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

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private void ReloadPalette()
    {
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private void SaveAsPalette()
    {
        SelectedPalette!.TryApplyChanges();

        IsSaving = true;
        SavePaletteImpl(SelectedPalette!.Data, true);
        IsSaving = false;
    }

    [ReactiveCommand(CanExecute = nameof(_canSave))]
    private void SavePalette()
    {
        SelectedPalette!.TryApplyChanges();

        IsSaving = true;
        SavePaletteImpl(SelectedPalette!.Data, false);
        IsSaving = false;
    }

    private static async void SavePaletteImpl(PaletteModel palette, bool save_as)
    {
        if (save_as || palette.FileUri is null)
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
            palette.FileUri = file.Path;
        }

        if (palette.FileUri is null)
        {
            return;
        }

        try
        {
            palette.TrySave();
            NotificationService.Info($"Saved symbol set to {palette.FileUri!.LocalPath}");
        }
        catch (Exception ex)
        {
            NotificationService.Error($"Failed to save symbol set to {palette.FileUri!.LocalPath}: {ex}");
        }
    }
}