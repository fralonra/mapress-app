using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class SymbolConfigViewModelBase<S, T, V> :
    ToolConfigViewModelBase<T>,
    ISymbolChangedNotify,
    ISymbolSetChangedNotify
    where S : ILastSelectedSymbolStorage
    where T : SymbolToolBase
    where V : SymbolViewModel
{
    private bool _syncSymbol = true;

    private readonly IObservable<bool> _hasMarkSelectedFlag;
    private IDisposable? _marksPipeline;

    protected abstract Collection<V> ValidSymbols { get; }

    [Reactive] private bool _hasMarkSelected;
    [Reactive] private bool _shouldAddLabel;

    [Reactive] private V? _selectedSymbol;

    public SymbolConfigViewModelBase(string key) : base(key)
    {
        if (_tool is null)
        {
            return;
        }

        SymbolSetService.Current.RegisterSymbolWatcher(this);
        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        ResetSymbols();

        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                if (!_syncSymbol || value is null)
                {
                    return;
                }

                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
                S.LastSymbol = SelectedSymbol?.SymbolId;
                S.LastSymbolSet = SelectedSymbol?.SymbolSetId;
            });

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

        Disposables.Add(documentPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _marksPipeline?.Dispose();

        SymbolSetService.Current.UnRegisterSymbolWatcher(this);
        SymbolSetService.Current.UnRegisterSymbolSetWatcher(this);
    }

    public void OnSymbolChanged(SymbolViewModel symbol)
    {
        if (symbol.SymbolSetId != _tool!.SymbolSetId ||
            symbol.SymbolId != _tool.SymbolId ||
            symbol is not V viewModel)
        {
            return;
        }

        _syncSymbol = false;
        SelectedSymbol = viewModel;
        _syncSymbol = true;
    }

    public void OnSymbolSetRegistered(Guid id)
    {
        ResetSymbols();
    }

    public void OnSymbolSetRemoved(Guid id)
    {
        ResetSymbols();
    }

    private void ResetSymbols()
    {
        var symbols = ValidSymbols;
        if (S.LastSymbol is ulong symbolId &&
            S.LastSymbolSet is Guid symbolSetId)
        {
            SelectedSymbol = symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            SelectedSymbol = symbols.FirstOrDefault();
        }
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

        var action = new ToggleMarkLabelAction("Toggle labels")
        {
            DocumentId = documentId,
            MarkIds = [.. marks]
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxes(documentId);
    }
}