using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ActionBarViewModel : ViewModelBase
{
    private readonly IObservable<bool> _canRedo;
    private readonly IObservable<bool> _canUndo;

    private ActionService? _actions;

    public ActionBarViewModel()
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