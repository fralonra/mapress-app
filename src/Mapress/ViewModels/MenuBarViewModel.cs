using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    private readonly IObservable<bool> _hasActivedDocumentFlag;
    private readonly IObservable<bool> _isRasterLayerFlag;
    private readonly IObservable<bool> _isVectorLayerFlag;

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    public ReadOnlyObservableCollection<LocalFileViewModel> RecentFiles { get; } = RecentFilesService.Current.List;

    [Reactive] private bool _hasActivedDocument;
    [Reactive] private bool _isBrushVisible = true;
    [Reactive] private bool _isGridVisible;
    [Reactive] private bool _isRasterLayer;
    [Reactive] private bool _isVectorLayer;

    public MenuBarViewModel()
    {
        _hasActivedDocumentFlag = this.WhenAnyValue(x => x.HasActivedDocument, (bool value) => value);
        _isRasterLayerFlag = this.WhenAnyValue(x => x.IsRasterLayer, (bool value) => value);
        _isVectorLayerFlag = this.WhenAnyValue(x => x.IsVectorLayer, (bool value) => value);

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value => HasActivedDocument = value is not null);
        var layerPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentLayer)
            .Subscribe(value =>
            {
                IsRasterLayer = value?.IsRaster() ?? false;
                IsVectorLayer = value?.IsVector() ?? false;
            });

        Disposables.Add(documentPipeline);
        Disposables.Add(layerPipeline);
    }

    [ReactiveCommand(CanExecute = nameof(_isVectorLayerFlag))]
    private async void AddExternalImage()
    {
        var storage = LifetimeService.Current.GetStorageProvider();
        if (storage is null)
        {
            return;
        }

        var workspace = WorkspaceService.Current;
        var project = workspace.CurrentProject;
        if (project is null)
        {
            return;
        }

        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var layer = workspace.CurrentLayer;
        if (layer is null || !layer.IsVector())
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open an image",
            FileTypeFilter = [FilePickerFileTypes.ImageAll]
        });

        if (files is not null && files.Count > 0)
        {
            var path = files[0].Path.LocalPath;
            if (path is not null)
            {
                try
                {
                    var external = project.TryLoadExternalImage(path);

                    var action = new ExternalAction("Add external image")
                    {
                        DocumentId = (Guid)documentId,
                        LayerId = layer.Id,
                        External = external
                    };

                    ActionService.Current?.ExecuteCommand(action);
                }
                catch (Exception ex)
                {
                    NotificationService.Error($"Failed to load external image from {path}: {ex}");
                }
            }
        }
    }

    [ReactiveCommand]
    private void OpenPaletteManager()
    {
        var window = new PaletteManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenProjectSettings()
    {
        var window = new ProjectSettingsWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenSymbolSetManager()
    {
        var window = new SymbolSetManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand(CanExecute = nameof(_isRasterLayerFlag))]
    private async Task RationalizeAsync()
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var layerId = workspace.CurrentLayerId;
        if (layerId is null)
        {
            return;
        }

        var window = LifetimeService.Current.MainWindow!;
        var dialog = new RationalizeDialog((Guid)documentId, (ulong)layerId);

        var result = await dialog.ShowDialog<RationalizeParameter[]?>(window);
        if (result is RationalizeParameter[] parameters)
        {
            var layer = LayerService.Current.Get((Guid)documentId, (ulong)layerId);
            if (layer is not RasterLayerModel model)
            {
                Serilog.Log.Error($"Trying to apply rationalize action on non-raster layer. Document id: {documentId}. Layer id: {layerId}");
                return;
            }

            var action = new RationalizeAction("Rationalize layer")
            {
                Parameters = parameters,
                Raw = model.TryRasterRaw()
            };
            ActionService.Current?.ExecuteCommand(action);
        }
    }

    [ReactiveCommand]
    private async Task ResizeDocumentAsync()
    {
        var workspace = WorkspaceService.Current;
        var documentId = workspace.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ResizeDocumentDialog((Guid)documentId);

        var result = await dialog.ShowDialog<ResizeParameters?>(window);
        if (result is ResizeParameters parameters)
        {
            var action = new ResizeDocumentAction("Resize document")
            {
                DocumentId = (Guid)documentId,
                Parameters = parameters
            };
            ActionService.Current?.ExecuteCommand(action);
        }
    }

    [ReactiveCommand(CanExecute = nameof(_hasActivedDocumentFlag))]
    private void ToggleBrush()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel((Guid)documentId!);
        viewModel?.ToggleBrushVisibility();
        IsBrushVisible = viewModel?.BrushVisible ?? false;
    }

    [ReactiveCommand(CanExecute = nameof(_hasActivedDocumentFlag))]
    private void ToggleGrid()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel((Guid)documentId!);
        viewModel?.ToggleGridVisibility();
        IsGridVisible = viewModel?.GridVisible ?? false;
    }
}
