using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DashesViewModel : ViewModelBase
{
    private readonly int _length;
    private readonly int _width;

    [Reactive] private double[] _dashes;
    [Reactive] private IImage? _thumbnail;

    public DashesViewModel() : this([])
    {
    }

    public DashesViewModel(double[] dashes, int length = 40, int width = 2)
    {
        _length = length;
        _width = width;

        Dashes = dashes;

        this.WhenAnyValue(x => x.Dashes)
            .Subscribe(_ => UpdateThumbnail());
    }

    private void UpdateThumbnail()
    {
        var bitmap = new RenderTargetBitmap(new PixelSize(_length, _width));

        var pen = new Pen(Brushes.Black, _width, new DashStyle(Dashes, 0));
        using (var context = bitmap.CreateDrawingContext())
        {
            var y = _width * 0.5;
            context.DrawLine(pen, new(0, y), new(_length, y));
        }

        Thumbnail = bitmap;
    }
}

public class CustomDashesViewModel(double[] dashes) : DashesViewModel(dashes);

public class DefaultDashesViewModel : DashesViewModel;