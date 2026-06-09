using System;
using System.Reactive.Disposables.Fluent;
using Avalonia.Input;
using Mapress.Common;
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

        var actionsPipeline = DataNotifierService.Current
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
    private void Save()
    {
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