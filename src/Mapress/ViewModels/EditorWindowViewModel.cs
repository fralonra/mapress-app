using System;
using DynamicData;
using DynamicData.Binding;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class EditorWindowViewModel : ViewModelBase
{
    private IDisposable? _marksPipeline;

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;
    public CanvasContextMenuViewModel CtxMenu { get; } = new();

    [Reactive] private bool _hasMarkSelected;

    public EditorWindowViewModel()
    {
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
    }
}
