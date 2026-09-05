using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class SymbolConfigViewModelBase<T> : ToolConfigViewModelBase<T>
    where T : SymbolToolBase
{
    private readonly IObservable<bool> _hasMarkSelectedFlag;
    private IDisposable? _marksPipeline;

    [Reactive] private bool _hasMarkSelected;
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public SymbolConfigViewModelBase(string key) : base(key)
    {
        if (_tool is null)
        {
            return;
        }

        _hasMarkSelectedFlag = this.WhenAnyValue(x => x.HasMarkSelected, (bool value) => value);

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                _marksPipeline?.Dispose();
                _marksPipeline = null;

                if (value is Guid documentId)
                {
                    _marksPipeline = DocumentService.Current.Get(documentId)!.SelectedMarks
                        .ToObservableChangeSet()
                        .ToCollection()
                        .Subscribe(value =>
                        {
                            // TODO: handle external marks
                            HasMarkSelected = value.Count > 0;
                        });
                }
            });
        this.WhenActivated(d =>
        {
            _marksPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
        });
    }

    [ReactiveCommand(CanExecute = nameof(_hasMarkSelectedFlag))]
    private void ToggleLabel()
    {
        if (!HasMarkSelected)
        {
            return;
        }

        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var marks = DocumentService.Current.Get(documentId)!.SelectedMarks;

        var action = new ToggleMarkLabelAction("Toggle Labels")
        {
            DocumentId = documentId,
            MarkIds = [.. marks]
        };

        ActionService.Current?.ExecuteCommand(action);
    }
}