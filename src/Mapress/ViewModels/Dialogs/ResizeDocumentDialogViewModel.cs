using System;
using Avalonia;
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

    [Reactive] private ushort _originalWidth;
    [Reactive] private ushort _originalHeight;

    [Reactive] private uint _containerWidth;
    [Reactive] private uint _containerHeight;

    [Reactive] private double _canvasX;
    [Reactive] private double _canvasY;

    [Reactive] private double _viewportX;
    [Reactive] private double _viewportY;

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
        OriginalWidth = data.Width;
        OriginalHeight = data.Height;

        this.WhenAnyValue(x => x.Width)
            .Subscribe(value =>
            {
                if (_syncModel && KeepRatio)
                {
                    var ratio = value / (double)_lastWidth;

                    _syncModel = false;
                    Height = (ushort)Math.Round(Height * ratio);
                    _syncModel = true;
                }

                var offset = value - OriginalWidth;
                MaxOffsetX = Math.Max(offset, 0);
                MinOffsetX = Math.Min(offset, 0);

                ContainerWidth = OriginalWidth + (uint)Math.Abs(offset);
                OffsetX = Math.Clamp(OffsetX, MinOffsetX, MaxOffsetX);
                ViewportX = (ContainerWidth - value) * 0.5;

                _lastWidth = value;
            });
        this.WhenAnyValue(x => x.Height)
            .Subscribe(value =>
            {
                if (_syncModel && KeepRatio)
                {
                    var ratio = value / (double)_lastHeight;

                    _syncModel = false;
                    Width = (ushort)Math.Round(Width * ratio);
                    _syncModel = true;
                }

                var offset = value - OriginalHeight;
                MaxOffsetY = Math.Max(offset, 0);
                MinOffsetY = Math.Min(offset, 0);

                ContainerHeight = OriginalHeight + (uint)Math.Abs(offset);
                OffsetY = Math.Clamp(OffsetY, MinOffsetY, MaxOffsetY);
                ViewportY = (ContainerHeight - value) * 0.5;

                _lastHeight = value;
            });
        this.WhenAnyValue(
                x => x.OffsetX,
                x => x.ViewportX
            )
            .Subscribe(_ => CanvasX = ViewportX + OffsetX);
        this.WhenAnyValue(
                x => x.OffsetY,
                x => x.ViewportY
            )
            .Subscribe(_ => CanvasY = ViewportY + OffsetY);
    }

    public void ChangeOffset(Vector offset)
    {
        OffsetX = Math.Clamp(OffsetX + (int)offset.X, MinOffsetX, MaxOffsetX);
        OffsetY = Math.Clamp(OffsetY + (int)offset.Y, MinOffsetY, MaxOffsetY);
    }

    [ReactiveCommand]
    private void CenterCanvas()
    {
        OffsetX = (int)(Math.Round((ContainerWidth - (double)OriginalWidth) * 0.5) - ViewportX);
        OffsetY = (int)(Math.Round((ContainerHeight - (double)OriginalHeight) * 0.5) - ViewportY);
    }

    [ReactiveCommand]
    private void Reset()
    {
        Width = OriginalWidth;
        Height = OriginalHeight;
        OffsetX = 0;
        OffsetY = 0;
    }

    [ReactiveCommand]
    private void ToggleKeepRatio()
    {
        KeepRatio = !KeepRatio;
    }
}