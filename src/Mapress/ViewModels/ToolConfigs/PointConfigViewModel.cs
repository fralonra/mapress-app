using System;
using System.Linq;
using System.Reactive.Disposables.Fluent;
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

public partial class PointConfigViewModel : ToolConfigViewModelBase<PointTool>
{
    private readonly IObservable<bool> _hasMarkSelectedFlag;
    private IDisposable? _marksPipeline;

    [Reactive] private bool _hasMarkSelected;
    [Reactive] private SymbolViewModel? _selectedSymbol;

    public PointConfigViewModel() : base(PointTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        _hasMarkSelectedFlag = this.WhenAnyValue(x => x.HasMarkSelected, (bool value) => value);

        var service = SymbolSetService.Current;
        var symbols = PointSymbolSelect.Symbols;

        if (service.LastPointSymbol is ulong symbolId &&
            service.LastPointSymbolSet is Guid symbolSetId)
        {
            _selectedSymbol = symbols
                .FirstOrDefault(x => x.SymbolSetId == symbolSetId && x.SymbolId == symbolId);
        }
        else
        {
            _selectedSymbol = symbols.FirstOrDefault();
        }

        this.WhenAnyValue(x => x.SelectedSymbol)
            .Subscribe(value =>
            {
                _tool.SymbolSetId = value?.SymbolSetId;
                _tool.SymbolId = value?.SymbolId;
                service.LastPointSymbol = _selectedSymbol?.SymbolId;
                service.LastPointSymbolSet = _selectedSymbol?.SymbolSetId;
            });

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