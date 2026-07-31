using System;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LabelPanelViewModel : ViewModelBase
{
    private IDisposable? _labelsPipeline;

    [Reactive] private LabelViewModel? _subViewModel;

    public LabelPanelViewModel()
    {
        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                if (value is null)
                {
                    _labelsPipeline?.Dispose();
                }
                else
                {
                    var documentId = (Guid)value;
                    _labelsPipeline = DocumentService.Current.GetSelectedMarks(documentId)
                        .ToObservableChangeSet()
                        .ToCollection()
                        .Subscribe(value =>
                        {
                            SubViewModel?.Dispose();

                            if (value.Count == 0)
                            {
                                SubViewModel = null;
                            }
                            else if (value.Count == 1)
                            {
                                var markId = value.First();
                                var model = LabelService.Current.GetOrRegister(documentId, markId);

                                if (model is null)
                                {
                                    SubViewModel = null;
                                }
                                else
                                {
                                    SymbolModel? symbol = null;

                                    var mark = DocumentService.Current.GetMark(documentId, markId)!;
                                    var symbol_id = mark.GetSymbolId();
                                    var symbol_set_id = mark.GetSymbolSetId();
                                    if (symbol_id is not null && symbol_set_id is not null)
                                    {
                                        if (Guid.TryParse(symbol_set_id, out Guid id))
                                        {
                                            var symbol_set = SymbolSetService.Current.Get(id);
                                            var data = symbol_set?.GetSymbol((ulong)symbol_id);
                                            if (data is not null)
                                            {
                                                symbol = new SymbolModel(data);
                                            }
                                        }
                                    }

                                    SubViewModel = new LabelViewModel(documentId, markId, model, symbol?.GetLabelStyle());
                                }
                            }
                            else
                            {
                                SubViewModel = null;
                            }
                        });
                }
            });
        this.WhenActivated(d =>
        {
            Disposable
                .Create(() => SubViewModel?.Dispose())
                .DisposeWith(d);

            _labelsPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
        });
    }
}
