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

public partial class MarkPanelViewModel : ViewModelBase
{
    private IDisposable? _marksPipeline;

    [Reactive] private MarkViewModel? _subViewModel;

    public MarkPanelViewModel()
    {
        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                if (value is null)
                {
                    _marksPipeline?.Dispose();
                }
                else
                {
                    var documentId = (Guid)value;
                    _marksPipeline = DocumentService.Current.GetSelectedMarks(documentId)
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

                                try
                                {
                                    var mark = DocumentService.Current.GetMark(documentId, markId)!;
                                    if (mark is BlockMarkModel block)
                                    {
                                        SubViewModel = new BlockMarkViewModel(block);
                                    }
                                    else if (mark is LabelMarkModel label)
                                    {
                                        SubViewModel = new LabelMarkViewModel(label);
                                    }
                                    else if (mark is LineMarkModel line)
                                    {
                                        SubViewModel = new LineMarkViewModel(line);
                                    }
                                    else if (mark is PointMarkModel point)
                                    {
                                        SubViewModel = new PointMarkViewModel(point);
                                    }
                                }
                                catch (Backend.Exception ex)
                                {
                                    Serilog.Log.Error($"Failed to create view model for mark: {ex}");
                                    SubViewModel = null;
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
            _marksPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
        });
    }
}
