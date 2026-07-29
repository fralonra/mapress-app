using System;
using System.Linq;
using System.Reactive.Disposables.Fluent;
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
                            if (value.Count == 0)
                            {
                                SubViewModel = null;
                            }
                            else if (value.Count == 1)
                            {
                                var markId = value.First();
                                var mark = DocumentService.Current.GetMark(documentId, markId)!;

                                var label = mark.GetLabel();
                                if (label is null)
                                {
                                    SubViewModel = null;
                                }
                                else
                                {
                                    SubViewModel = new LabelViewModel(new LabelModel(label));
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
            _labelsPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
        });
    }
}
