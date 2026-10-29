using System;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public sealed partial class CanvasContextMenuViewModel : ViewModelBase
{
    [Reactive] private bool _canPaste;
    [Reactive] private bool _targetOnMark;

    public CanvasContextMenuViewModel()
    {
        var canPastePipeline = ClipboardService.Current
            .WhenAnyValue(x => x.HasItems)
            .Subscribe(value => CanPaste = value);
        var targetOnMarkPipeline = ContextMenuService.Current
            .WhenAnyValue(x => x.TargetOnMark)
            .Subscribe(value => TargetOnMark = value);

        Disposables.Add(canPastePipeline);
        Disposables.Add(targetOnMarkPipeline);
    }
}