using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public sealed partial class GlobalCmdsViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canRedo;
    private readonly IObservable<bool> _canUndo;

    [Reactive] public ActionService? _actions;

    [Reactive] public CommandBinding _closeEditorCB;
    [Reactive] public CommandBinding _exitAppCB;
    [Reactive] public CommandBinding _exportCB;
    [Reactive] public CommandBinding _newProjectCB;
    [Reactive] public CommandBinding _openCB;
    [Reactive] public CommandBinding _redoCB;
    [Reactive] public CommandBinding _saveAsCB;
    [Reactive] public CommandBinding _saveCB;
    [Reactive] public CommandBinding _undoCB;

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

        var actionsPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                if (value is Guid id)
                {
                    Actions = DocumentService.Current.Get(id)!.Action;
                }
                else
                {
                    Actions = null;
                }
            });
        this.WhenActivated(d => actionsPipeline.DisposeWith(d));

        CloseEditorCB = new("_Close", new(Key.W, KeyModifiers.Control), CloseEditorCommand);
        ExitAppCB = new("E_xit", new(Key.Q, KeyModifiers.Control), ExitAppCommand);
        ExportCB = new("Ex_port", new(Key.X, KeyModifiers.Control), ExportCommand);
        NewProjectCB = new("_New", new(Key.N, KeyModifiers.Control), NewProjectCommand);
        OpenCB = new("_Open", new(Key.O, KeyModifiers.Control), OpenCommand);
        RedoCB = new("_Redo", new(Key.Y, KeyModifiers.Control), RedoCommand);
        SaveAsCB = new("Save _As", new(Key.S, KeyModifiers.Control | KeyModifiers.Shift), SaveAsCommand);
        SaveCB = new("_Save", new(Key.S, KeyModifiers.Control), SaveCommand);
        UndoCB = new("_Undo", new(Key.Z, KeyModifiers.Control), UndoCommand);
    }

    [ReactiveCommand]
    private void CloseEditor()
    {
        LifetimeService.Current.CloseEditor();
    }

    [ReactiveCommand]
    private void ExitApp()
    {
        LifetimeService.Current.Shutdown();
    }

    [ReactiveCommand]
    private async void Export()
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

                Serilog.Log.Information($"Export document to {path}");
            }
            catch (System.Exception ex)
            {
                Serilog.Log.Error($"Failed to export document to {path}: {ex}");
            }
        }
    }

    [ReactiveCommand]
    private void NewProject()
    {
    }

    [ReactiveCommand]
    private async void Open()
    {
        var storage = LifetimeService.Current.GetStorageProvider();
        if (storage is null)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open a Project",
            FileTypeFilter = [new FilePickerFileType("Mapress Files") { Patterns = ["*.mpp"] }],
        });

        if (files is not null && files.Count > 0)
        {
            var path = files[0].Path.LocalPath;
            if (path is not null)
            {
                try
                {
                    var workspace = WorkspaceService.Current;
                    var project = BackendMethods.LoadProject(path);
                    var model = new ProjectModel(project);
                    var id = ProjectService.Current.Register(model);
                    workspace.OpenProject(id);

                    Serilog.Log.Information($"Loaded project from {path}");
                }
                catch (System.Exception ex)
                {
                    Serilog.Log.Error($"Failed to load project from {path}: {ex}");
                }
            }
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
    private async void SaveAs()
    {
        SaveProjectImpl(true);
    }

    [ReactiveCommand]
    private async void Save()
    {
        SaveProjectImpl(false);
    }

    [ReactiveCommand(CanExecute = nameof(_canUndo))]
    private void Undo()
    {
        if (ActionService.Current is ActionService service)
        {
            service.Undo();
        }
    }

    private static async void SaveProjectImpl(bool save_as)
    {
        var project = WorkspaceService.Current.CurrentProject;
        if (project is null)
        {
            return;
        }

        if (save_as || project.FileUri is null)
        {
            var storage = LifetimeService.Current.GetStorageProvider();
            if (storage is null)
            {
                return;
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
                return;
            }
            project.FileUri = file.Path;
        }

        if (project.FileUri is null)
        {
            return;
        }

        try
        {
            project.TrySave();
            Serilog.Log.Information($"Saved project to {project.FileUri!.LocalPath}");
        }
        catch (System.Exception ex)
        {
            Serilog.Log.Error($"Failed to save project to {project.FileUri!.LocalPath}: {ex}");
        }
    }
}