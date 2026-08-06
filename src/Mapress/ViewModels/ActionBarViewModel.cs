using System;
using System.Collections.ObjectModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Services;
using ReactiveUI;

namespace Mapress.ViewModels;

public partial class ActionBarViewModel : ViewModelBase
{
    private IDisposable? _historyPipeline;

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    private ReadOnlyObservableCollection<ActionViewModel> _history;
    public ReadOnlyObservableCollection<ActionViewModel> History => _history;


    public ActionBarViewModel()
    {
        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                _historyPipeline?.Dispose();
                _historyPipeline = null;

                if (value is Guid documentId)
                {
                    var action = DocumentService.Current.GetActions(documentId);

                    _historyPipeline = action.History()
                        .ToObservableChangeSet()
                        .Transform(x =>
                        {
                            var label = string.Empty;
                            if (x is ActionBase actionBase)
                            {
                                label = actionBase.Label;
                            }
                            return new ActionViewModel(x, label, false);
                        })
                        .ObserveOn(RxApp.MainThreadScheduler)
                        .Bind(out _history)
                        .Subscribe();
                }
            });
        this.WhenActivated(d =>
        {
            _historyPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
        });
    }
}