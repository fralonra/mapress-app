using System;
using Mapress.Services;
using ReactiveUI;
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

    private ushort _lastWidth;
    private ushort _lastHeight;

    private bool _syncModel = true;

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
        _lastWidth = Width;
        _lastHeight = Height;

        this.WhenAnyValue(x => x.Width)
            .Subscribe(value =>
            {
                if (_syncModel && KeepRatio)
                {
                    var ratio = value / (double)_lastWidth;

                    _syncModel = false;
                    Height = (ushort)(Height * ratio);
                    _syncModel = true;
                }

                _lastWidth = value;
            });
        this.WhenAnyValue(x => x.Height)
            .Subscribe(value =>
            {
                if (_syncModel && KeepRatio)
                {
                    var ratio = value / (double)_lastHeight;

                    _syncModel = false;
                    Width = (ushort)(Width * ratio);
                    _syncModel = true;
                }

                _lastHeight = value;
            });
    }

    [ReactiveCommand]
    private void ToggleKeepRatio()
    {
        KeepRatio = !KeepRatio;
    }
}