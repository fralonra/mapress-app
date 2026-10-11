using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ActionBarViewModel : ViewModelBase
{
    private IDisposable? _historyPipeline;
    private IDisposable? _historyCursorPipeline;

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    private ReadOnlyObservableCollection<ActionViewModel> _history;
    public ReadOnlyObservableCollection<ActionViewModel> History => _history;

    [Reactive] private int _currentHistory = -1;
    [Reactive] private bool _isUnchanged;

    public ActionBarViewModel()
    {
        this.WhenAnyValue(x => x.CurrentHistory)
            .Subscribe(value =>
            {
                var service = ActionService.Current;
                if (service is null)
                {
                    return;
                }

                while (service.Cursor != value)
                {
                    if (service.Cursor > value)
                    {
                        service.Undo();
                    }
                    else
                    {
                        service.Redo();
                    }
                }

                IsUnchanged = value == -1;
            });

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                _historyPipeline?.Dispose();
                _historyCursorPipeline?.Dispose();

                _historyPipeline = null;
                _historyCursorPipeline = null;

                if (value is Guid documentId)
                {
                    var service = DocumentService.Current.Get(documentId)!.Action;

                    _historyPipeline = service.History
                        .ToObservableChangeSet()
                        .Transform(x =>
                        {
                            var label = string.Empty;
                            if (x is ActionBase actionBase)
                            {
                                label = actionBase.Label;
                            }
                            return new ActionViewModel(x, label);
                        })
                        .ObserveOn(RxApp.MainThreadScheduler)
                        .Bind(out _history)
                        .Subscribe();
                    _historyCursorPipeline = service
                        .WhenAnyValue(x => x.Cursor)
                        .Subscribe(value =>
                        {
                            for (var i = 0; i < History.Count; i++)
                            {
                                History[i].IsCurrent = i == value;
                                History[i].IsDone = i <= value;
                            }

                            CurrentHistory = value;
                        });
                }
            });

        Disposables.Add(documentPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _historyPipeline?.Dispose();
        _historyCursorPipeline?.Dispose();
    }

    [ReactiveCommand]
    private void Reset()
    {
        CurrentHistory = -1;
    }
}