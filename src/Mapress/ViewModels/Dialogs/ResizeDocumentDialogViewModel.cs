using System;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public record ResizeParameters(
    ushort Width,
    ushort Height,
    int OffsetX,
    int OffsetY
);

public partial class ResizeDocumentDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Resize Document";

    public Guid Id { get; }

    [Reactive] private ushort _width;
    [Reactive] private ushort _height;

    [Reactive] private int _offsetX;
    [Reactive] private int _maxOffsetX;
    [Reactive] private int _minOffsetX;

    [Reactive] private int _offsetY;
    [Reactive] private int _maxOffsetY;
    [Reactive] private int _minOffsetY;

    [Reactive] private bool _keepRatio;

    public ResizeDocumentDialogViewModel(Guid id)
    {
        Id = id;

        var data = DocumentService.Current.Get(id)!;
        Width = data.Width;
        Height = data.Height;
    }

    [ReactiveCommand]
    private void ToggleKeepRatio()
    {
        KeepRatio = !KeepRatio;
    }
}