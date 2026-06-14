using System;
using System.Linq;
using System.Reactive.Disposables.Fluent;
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

    private ActionService? _actions;

    [Reactive] public CommandBinding _closeEditorCB;
    [Reactive] public CommandBinding _exitAppCB;
    [Reactive] public CommandBinding _newProjectCB;
    [Reactive] public CommandBinding _openCB;
    [Reactive] public CommandBinding _redoCB;
    [Reactive] public CommandBinding _saveCB;
    [Reactive] public CommandBinding _undoCB;

    public static GlobalCmdsViewModel Current { get; } = new();

    private GlobalCmdsViewModel()
    {
        _canRedo = this.WhenAnyValue(
            x => x._actions,
            x => x._actions!.CanRedo,
            (service, canRedo) => service != null && canRedo
        );
        _canUndo = this.WhenAnyValue(
            x => x._actions,
            x => x._actions!.CanUndo,
            (service, canUndo) => service != null && canUndo
        );

        var actionsPipeline = WorkspaceService.Current
               .WhenAnyValue(x => x.CurrentDocumentId)
               .Subscribe(value =>
               {
                   if (value is Guid id)
                   {
                       _actions = DocumentService.Current.GetActions(id);
                   }
                   else
                   {
                       _actions = null;
                   }
               });
        this.WhenActivated(d => actionsPipeline.DisposeWith(d));

        CloseEditorCB = new("_Close", new(Key.W, KeyModifiers.Control), CloseEditorCommand);
        ExitAppCB = new("E_xit", new(Key.Q, KeyModifiers.Control), ExitAppCommand);
        NewProjectCB = new("_New", new(Key.N, KeyModifiers.Control), NewProjectCommand);
        OpenCB = new("_Open", new(Key.O, KeyModifiers.Control), OpenCommand);
        RedoCB = new("_Redo", new(Key.Y, KeyModifiers.Control), RedoCommand);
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
    private void NewProject()
    {
    }

    [ReactiveCommand]
    private async void Open()
    {
        var storage = LifetimeService.Current.MainWindow?.StorageProvider;
        if (storage is null)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open a Project",
            FileTypeFilter = [new FilePickerFileType("Mapress Files") { Patterns = ["*.mpp"] }],
        });

        if (files is not null)
        {
            var path = files.FirstOrDefault()?.Path.AbsolutePath.ToString();
            if (path is not null)
            {
                try
                {
                    var workspace = WorkspaceService.Current;
                    var project = BackendMethods.LoadProject(path);
                    var model = new ProjectModel(project);
                    var id = ProjectService.Current.Register(model);
                    if (workspace.CurrentProjectId is Guid prevId)
                    {
                        workspace.RemoveProject(prevId);
                    }
                    workspace.SetCurrentProject(id);

                    Serilog.Log.Information($"Loaded project from {path}");
                }
                catch (Backend.Exception ex)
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
            SharedInfoService.Current.RequestRedraw();
        }
    }

    [ReactiveCommand]
    private async void Save()
    {
        var storage = LifetimeService.Current.MainWindow?.StorageProvider;
        if (storage is null)
        {
            return;
        }

        var project = WorkspaceService.Current.CurrentProject;
        if (project is null)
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

        if (file is not null)
        {
            var path = file.Path.AbsolutePath.ToString();
            try
            {
                project.Save(path);
                Serilog.Log.Information($"Saved project to {path}");
            }
            catch (Backend.Exception ex)
            {
                Serilog.Log.Error($"Failed to save project to {path}: {ex}");
            }
        }
    }

    [ReactiveCommand(CanExecute = nameof(_canUndo))]
    private void Undo()
    {
        if (ActionService.Current is ActionService service)
        {
            service.Undo();
            SharedInfoService.Current.RequestRedraw();
        }
    }
}