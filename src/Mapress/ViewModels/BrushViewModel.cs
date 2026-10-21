using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public sealed partial class BrushViewModel : ViewModelBase
{
    public Brush.Brush Data { get; }

    [Reactive] private int _size = 24;
    [Reactive] private IImage? _thumbnail;

    public BrushViewModel(Brush.Brush data)
    {
        Data = data;

        UpdateThumbnail();
    }

    private void UpdateThumbnail()
    {
        var buffer = Data.Thumbnail(Size);

        var bitmap = new WriteableBitmap(
            new PixelSize(Size, Size),
            new Vector(96, 96),
            PixelFormat.Bgra8888,
            AlphaFormat.Unpremul
        );

        using (var frameBuffer = bitmap.Lock())
        {
            unsafe
            {
                var basePtr = (byte*)frameBuffer.Address;
                for (int y = 0; y < Size; y++)
                {
                    byte* rowPtr = basePtr + (y * frameBuffer.RowBytes);
                    for (int x = 0; x < Size; x++)
                    {
                        var pixelOffset = x * 4;
                        rowPtr[pixelOffset + 0] = 0;
                        rowPtr[pixelOffset + 1] = 0;
                        rowPtr[pixelOffset + 2] = 0;
                        rowPtr[pixelOffset + 3] = (byte)(buffer[y * Size + x] * 255);
                    }
                }
            }
        }

        Thumbnail = bitmap;
    }
}