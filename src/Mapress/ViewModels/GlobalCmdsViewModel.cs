using System;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Mapress.Actions;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public sealed partial class GlobalCmdsViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canRedo;
    private readonly IObservable<bool> _canUndo;
    private readonly IObservable<bool> _isRasterLayerFlag;

    public CommandBinding CloseEditorCB { get; }
    public CommandBinding CopyCB { get; }
    public CommandBinding CutCB { get; }
    public CommandBinding DeleteLayerCB { get; }
    public CommandBinding DeleteMarkCB { get; }
    public CommandBinding DeselectMarkCB { get; }
    public CommandBinding DuplicateCB { get; }
    public CommandBinding ExitAppCB { get; }
    public CommandBinding ExportCB { get; }
    public CommandBinding MoveMarkDownCB { get; }
    public CommandBinding MoveMarkToBottomCB { get; }
    public CommandBinding MoveMarkToTopCB { get; }
    public CommandBinding MoveMarkUpCB { get; }
    public CommandBinding NewLayerRasterCB { get; }
    public CommandBinding NewLayerVectorCB { get; }
    public CommandBinding NewProjectCB { get; }
    public CommandBinding OpenCB { get; }
    public CommandBinding PasteCB { get; }
    public CommandBinding RedoCB { get; }
    public CommandBinding SaveAsCB { get; }
    public CommandBinding SaveCB { get; }
    public CommandBinding UndoCB { get; }
    public CommandBinding ZoomInCB { get; }
    public CommandBinding ZoomOutCB { get; }
    public CommandBinding ZoomToOriginalCB { get; }

    [Reactive] private ActionService? _actions;

    [Reactive] private bool _isRasterLayer;

    public static GlobalCmdsViewModel Current { get; } = new();

    private GlobalCmdsViewModel()
    {
        _canRedo = this.WhenAnyValue(
            x => x.Actions,
            x => x.Actions!.CanRedo,
            (service, canRedo) => service is not null && canRedo
        );
        _canUndo = this.WhenAnyValue(
            x => x.Actions,
            x => x.Actions!.CanUndo,
            (service, canUndo) => service is not null && canUndo
        );
        _isRasterLayerFlag = this.WhenAnyValue(x => x.IsRasterLayer, (bool value) => value);

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                Actions = null;

                if (value is Guid id)
                {
                    var document = DocumentService.Current.Get(id)!;

                    Actions = document.Action;
                }
            });
        var layerPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentLayer)
            .Subscribe(value =>
            {
                IsRasterLayer = value?.IsRaster() ?? false;
            });

        Disposables.Add(documentPipeline);
        Disposables.Add(layerPipeline);

        CloseEditorCB = new("_Close", new(Key.W, KeyModifiers.Control), CloseEditorCommand);
        CopyCB = new("_Copy", new(Key.C, KeyModifiers.Control), CopyCommand);
        CutCB = new("Cu_t", new(Key.X, KeyModifiers.Control), CutCommand);
        DeleteLayerCB = new("_Delete", DeleteLayerCommand);
        DeleteMarkCB = new("_Delete", new(Key.Delete), DeleteMarkCommand);
        DeselectMarkCB = new("D_eselect", new(Key.Escape), DeselectMarkCommand);
        DuplicateCB = new("_Duplicate", new(Key.D, KeyModifiers.Control), DuplicateCommand);
        ExitAppCB = new("_Quit", new(Key.Q, KeyModifiers.Control), ExitAppCommand);
        ExportCB = new("Ex_port", new(Key.X, KeyModifiers.Control | KeyModifiers.Shift), ExportCommand);
        MoveMarkDownCB = new("Move D_own", new(Key.PageDown), MoveMarkDownCommand);
        MoveMarkToBottomCB = new("Move to _Bottom", new(Key.End), MoveMarkToBottomCommand);
        MoveMarkToTopCB = new("Move to To_p", new(Key.Home), MoveMarkToTopCommand);
        MoveMarkUpCB = new("Move _Up", new(Key.PageUp), MoveMarkUpCommand);
        NewLayerRasterCB = new("New _Raster Layer", NewLayerRasterCommand);
        NewLayerVectorCB = new("New _Vector Layer", NewLayerVectorCommand);
        NewProjectCB = new("_New", new(Key.N, KeyModifiers.Control), NewProjectCommand);
        OpenCB = new("_Open", new(Key.O, KeyModifiers.Control), OpenCommand);
        PasteCB = new("_Paste", new(Key.V, KeyModifiers.Control), PasteCommand);
        RedoCB = new("_Redo", new(Key.Y, KeyModifiers.Control), RedoCommand);
        SaveAsCB = new("Save _As", new(Key.S, KeyModifiers.Control | KeyModifiers.Shift), SaveAsCommand);
        SaveCB = new("_Save", new(Key.S, KeyModifiers.Control), SaveCommand);
        UndoCB = new("_Undo", new(Key.Z, KeyModifiers.Control), UndoCommand);
        ZoomInCB = new("Zoom In", new(Key.Add), ZoomInCommand);
        ZoomToOriginalCB = new("Zoom 1:1", new(Key.D1), ZoomToOriginalCommand);
        ZoomOutCB = new("Zoom Out", new(Key.Subtract), ZoomOutCommand);

        // Extra keys handle
        CommandBinding zoomInCB = new("Zoom In", new(Key.OemPlus), ZoomInCommand);
        CommandBinding zoomOutCB = new("Zoom Out", new(Key.OemMinus), ZoomOutCommand);

        CommandBinding[] cbs = [
            CloseEditorCB,
            CopyCB,
            CutCB,
            DeleteMarkCB,
            DeselectMarkCB,
            DuplicateCB,
            ExitAppCB,
            ExportCB,
            MoveMarkDownCB,
            MoveMarkToBottomCB,
            MoveMarkToTopCB,
            MoveMarkUpCB,
            NewProjectCB,
            OpenCB,
            PasteCB,
            RedoCB,
            SaveAsCB,
            SaveCB,
            UndoCB,
            ZoomInCB,
            ZoomToOriginalCB,
            ZoomOutCB,
            zoomInCB,
            zoomOutCB
        ];
        var bindings = cbs
            .Where(x => x.Hotkey is not null)
            .Select(x => new KeyBinding
            {
                Gesture = x.Hotkey!,
                Command = x.Action
            });

        HotKeyService.Current.RegisterBindings(typeof(EditorWindow), bindings);
    }

    [ReactiveCommand]
    private async Task CloseEditorAsync()
    {
        await LifetimeService.Current.TrySwitchWindow<StartupWindow>();
    }

    [ReactiveCommand]
    private void Copy()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count == 0)
        {
            return;
        }

        ClipboardService.Current.SetSource(documentId, [.. selectedMarks]);
    }

    [ReactiveCommand]
    private void Cut()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count == 0)
        {
            return;
        }

        var marks = selectedMarks
            .ToArray()
            .Select(x => MarkService.Current.Get(documentId, x)!.Data)
            .ToArray();

        var label = selectedMarks.Count == 1 ? "Remove mark" : "Remove marks";
        ActionService.Current?.ExecuteCommand(
            new RemoveMarkAction(label)
            {
                DocumentId = documentId,
                MarkIds = [.. selectedMarks]
            });

        ClipboardService.Current.SetSource(documentId, marks);
    }

    [ReactiveCommand]
    private void DeleteLayer(ulong? layerId)
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        layerId ??= WorkspaceService.Current.CurrentLayerId;
        if (layerId is not ulong selectedLayerId)
        {
            return;
        }

        var document = WorkspaceService.Current.CurrentDocument!;
        ActionService.Current?.ExecuteCommand(
            new RemoveLayerAction("Remove layer")
            {
                DocumentId = documentId,
                Index = (ulong)document.Layers.IndexOf(selectedLayerId),
                LayerId = selectedLayerId
            });
    }

    [ReactiveCommand]
    private void DeleteMark(ulong[]? markIds)
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (markIds is ulong[] ids)
        {
            var label = ids.Length == 1 ? "Remove mark" : "Remove marks";
            ActionService.Current?.ExecuteCommand(
                new RemoveMarkAction(label)
                {
                    DocumentId = documentId,
                    MarkIds = ids
                });
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count == 0)
        {
            return;
        }

        {
            var label = selectedMarks.Count == 1 ? "Remove mark" : "Remove marks";
            ActionService.Current?.ExecuteCommand(
                new RemoveMarkAction(label)
                {
                    DocumentId = documentId,
                    MarkIds = [.. selectedMarks]
                });
        }
    }

    [ReactiveCommand]
    private void DeselectMark()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count == 0)
        {
            return;
        }

        DocumentService.Current.DeselectAllMarks(documentId);
        ChoreographyService.MarkStaleBoundingBoxes(documentId);
    }

    [ReactiveCommand]
    private void Duplicate()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count == 0)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayerId is not ulong layerId)
        {
            return;
        }

        if (!WorkspaceService.Current.CurrentLayer!.IsVector())
        {
            return;
        }

        var action = new PasteAction("Duplicate mark")
        {
            DstDocumentId = documentId,
            SrcDocumentId = documentId,
            LayerId = layerId
        };

        action.SetTargets([.. selectedMarks]);

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxes(documentId);
    }

    [ReactiveCommand]
    private async Task ExitAppAsync()
    {
        await LifetimeService.Current.TryShutdown();
    }

    [ReactiveCommand]
    private async Task Export()
    {
        var storage = LifetimeService.Current.GetStorageProvider();
        if (storage is null)
        {
            return;
        }

        var project = WorkspaceService.Current.CurrentProject;
        if (project is null)
        {
            return;
        }

        var document = WorkspaceService.Current.CurrentDocument;
        if (document is null)
        {
            return;
        }

        var folder = await storage.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
        var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export Document",
            FileTypeChoices = [new FilePickerFileType("Image Files") { Patterns = ["*.png"] }],
            SuggestedFileName = $"{document.Name}.png",
            SuggestedStartLocation = folder,
        });

        if (file is not null)
        {
            var path = file.Path.LocalPath;
            try
            {
                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
                viewModel!.ExportrDocument(path);

                NotificationService.Current.Info($"Export document to {path}");
            }
            catch (System.Exception ex)
            {
                NotificationService.Current.Error($"Failed to export document to {path}: {ex}");
            }
        }
    }

    [ReactiveCommand]
    private void MoveMarkDown()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayer is not VectorLayerModel layer)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count != 1)
        {
            return;
        }

        var from = layer.Marks.IndexOf(selectedMarks.First());
        if (from > 0)
        {
            MoveMark(documentId, layer.Id, from, from - 1);
        }
    }

    [ReactiveCommand]
    private void MoveMarkToBottom()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayer is not VectorLayerModel layer)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count != 1)
        {
            return;
        }

        var from = layer.Marks.IndexOf(selectedMarks.First());
        if (from > 0)
        {
            MoveMark(documentId, layer.Id, from, 0);
        }
    }

    [ReactiveCommand]
    private void MoveMarkToTop()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayer is not VectorLayerModel layer)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count != 1)
        {
            return;
        }

        var from = layer.Marks.IndexOf(selectedMarks.First());
        if (from < layer.Marks.Count - 1)
        {
            MoveMark(documentId, layer.Id, from, layer.Marks.Count - 1);
        }
    }

    [ReactiveCommand]
    private void MoveMarkUp()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayer is not VectorLayerModel layer)
        {
            return;
        }

        var selectedMarks = DocumentService.Current.Get(documentId)!.SelectedMarks;
        if (selectedMarks.Count != 1)
        {
            return;
        }

        var from = layer.Marks.IndexOf(selectedMarks.First());
        if (from < layer.Marks.Count - 1)
        {
            MoveMark(documentId, layer.Id, from, from + 1);
        }
    }

    [ReactiveCommand]
    private void NewLayerRaster()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var action = new AddLayerAction("Add raster layer")
        {
            DocumentId = documentId,
            IsRaster = true
        };
        ActionService.Current?.ExecuteCommand(action);

        if (action.LayerId is ulong id)
        {
            var layer = LayerService.Current.Get(documentId, id)!;
            if (layer is RasterLayerModel model)
            {
                model.PaletteId = PaletteService.Current.List().First().Value.Id;
            }

            var document = WorkspaceService.Current.CurrentDocument!;
            document.Layer = id;
        }
    }

    [ReactiveCommand]
    private void NewLayerVector()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var action = new AddLayerAction("Add vector layer")
        {
            DocumentId = documentId
        };
        ActionService.Current?.ExecuteCommand(action);

        if (action.LayerId is ulong id)
        {
            var document = WorkspaceService.Current.CurrentDocument!;
            document.Layer = id;
        }
    }

    [ReactiveCommand]
    private async Task NewProjectAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        if (ActionService.Current?.HasUnsavedChanges ?? false)
        {
            var dialog = new QuitConfirmDialog();
            if (!await dialog.ShowDialog<bool?>(window) ?? false)
            {
                return;
            }
        }

        {
            var dialog = new NewProjectDialog();

            var result = await dialog.ShowDialog<NewProjectParameter?>(window);
            if (result is NewProjectParameter parameter)
            {
                WorkspaceService.Current.NewProjectAndSetCurrent(parameter);
            }
        }
    }

    [ReactiveCommand]
    private async Task<bool> Open(string? path)
    {
        Uri? uri = null;
        if (path is null)
        {
            var storage = LifetimeService.Current.GetStorageProvider();
            if (storage is null)
            {
                return false;
            }

            var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open a Project",
                FileTypeFilter = [new FilePickerFileType("Mapress Files") { Patterns = ["*.mpp"] }],
            });

            if (files is not null && files.Count > 0)
            {
                uri = files[0].Path;
                path = uri.LocalPath;
            }
        }

        if (path is null)
        {
            return false;
        }

        uri ??= new Uri(path);

        try
        {
            var workspace = WorkspaceService.Current;
            var project = BackendMethods.LoadProject(path);
            var model = new ProjectModel(project)
            {
                FileUri = uri
            };
            var id = ProjectService.Current.Register(model);
            workspace.OpenProject(id);

            // Yield here so that modification on recent file list
            // won't prevent menu from closing
            await Task.Yield();

            RecentFilesService.Current.Open(uri);
            NotificationService.Current.Info($"Loaded project from {path}");
        }
        catch (System.Exception ex)
        {
            NotificationService.Current.Error($"Failed to load project from {path}: {ex}");

            RecentFilesService.Current.Remove(uri);
            return false;
        }

        return true;
    }

    [ReactiveCommand]
    private void Paste()
    {
        if (!ClipboardService.Current.HasItems)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        if (WorkspaceService.Current.CurrentLayerId is not ulong layerId)
        {
            return;
        }

        if (!WorkspaceService.Current.CurrentLayer!.IsVector())
        {
            return;
        }

        var source = ClipboardService.Current.GetSource();
        if (source is null)
        {
            return;
        }

        var action = new PasteAction("Paste mark")
        {
            DstDocumentId = documentId,
            SrcDocumentId = source.Value.Item1,
            LayerId = layerId
        };

        if (source.Value.Item2 is ulong[] markIds)
        {
            action.SetTargets(markIds);
        }
        if (source.Value.Item3 is Mark[] marks)
        {
            action.SetTargets(marks);
        }

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxes(documentId);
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

    [ReactiveCommand(CanExecute = nameof(_canRedo))]
    private void Redo()
    {
        if (ActionService.Current is ActionService service)
        {
            service.Redo();
        }
    }

    [ReactiveCommand]
    private async Task<bool> SaveAs()
    {
        return await SaveProjectImpl(true);
    }

    [ReactiveCommand]
    private async Task<bool> Save()
    {
        return await SaveProjectImpl(false);
    }

    [ReactiveCommand(CanExecute = nameof(_canUndo))]
    private void Undo()
    {
        if (ActionService.Current is ActionService service)
        {
            service.Undo();
        }
    }

    [ReactiveCommand]
    private void ZoomIn()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.Zoom(SettingService.Current.Settings.ZoomStep);
    }

    [ReactiveCommand]
    private void ZoomOut()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.Zoom(-SettingService.Current.Settings.ZoomStep);
    }

    [ReactiveCommand]
    private void ZoomToOriginal()
    {
        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.ZoomTo(1);
        viewModel?.TranslateToCenter();
    }

    private static void MoveMark(Guid documentId, ulong layerId, int from, int to)
    {
        var action = new MoveMarkAction("Move mark")
        {
            DocumentId = documentId,
            LayerId = layerId,
            From = from,
            To = to
        };
        ActionService.Current?.ExecuteCommand(action);
    }

    private static async Task<bool> SaveProjectImpl(bool save_as)
    {
        var project = WorkspaceService.Current.CurrentProject;
        if (project is null)
        {
            return false;
        }

        var newlySaved = false;
        if (save_as || project.FileUri is null)
        {
            var storage = LifetimeService.Current.GetStorageProvider();
            if (storage is null)
            {
                return false;
            }

            var folder = await storage.TryGetWellKnownFolderAsync(WellKnownFolder.Documents);
            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Save Project",
                FileTypeChoices = [new FilePickerFileType("Mapress Files") { Patterns = ["*.mpp"] }],
                SuggestedFileName = project.Name,
                SuggestedStartLocation = folder,
            });

            if (file is null)
            {
                return false;
            }
            project.FileUri = file.Path;
            newlySaved = true;
        }

        if (project.FileUri is null)
        {
            return false;
        }

        try
        {
            project.TrySave();
            project.MarkChangesSaved();
            NotificationService.Current.Info($"Saved project to {project.FileUri!.LocalPath}");

            ActionService.Current?.MarkChangesSaved();

            if (newlySaved)
            {
                RecentFilesService.Current.Open(project.FileUri);
            }
        }
        catch (System.Exception ex)
        {
            NotificationService.Current.Error($"Failed to save project to {project.FileUri!.LocalPath}: {ex}");
            return false;
        }

        return true;
    }
}