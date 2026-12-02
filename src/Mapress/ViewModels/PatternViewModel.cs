using System;
using System.IO;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using Mapress.Backend;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum PatternType
{
    Circle,
    Svg
}

public partial class PatternViewModel : ViewModelBase
{
    private static readonly PatternType[] _types = [PatternType.Svg];
    public static PatternType[] Types
    {
        get => _types;
    }

    [Reactive] private Pattern _data;

    [Reactive] private PatternType _type = PatternType.Svg;
    [Reactive] private bool _isCircle;
    [Reactive] private bool _isSvg;

    [Reactive] private string _svg;
    [Reactive] private double _x;
    [Reactive] private double _y;
    [Reactive] private double _width;
    [Reactive] private double _height;

    public PatternViewModel(Pattern data)
    {
        if (data is Pattern.Circle)
        {
            Type = PatternType.Circle;
        }
        else if (data is Pattern.Svg svg)
        {
            Type = PatternType.Svg;
            Svg = svg.Source;
            X = svg.X;
            Y = svg.Y;
            Width = svg.Width;
            Height = svg.Height;
        }

        Data = data;

        this.WhenAnyValue(x => x.Type)
            .Subscribe(value =>
            {
                IsCircle = value == PatternType.Circle;
                IsSvg = value == PatternType.Svg;
            });
        this.WhenAnyValue(
                x => x.Svg,
                x => x.X,
                x => x.Y,
                x => x.Width,
                x => x.Height
            )
            .Skip(1)
            .Subscribe(_ => UpdateData());
    }

    private void UpdateData()
    {
        switch (Type)
        {
            case PatternType.Circle:
                break;
            case PatternType.Svg:
                Data = new Pattern.Svg(Svg, X, Y, Width, Height);
                break;
        }
    }

    [ReactiveCommand]
    private async Task CopySVGAsync()
    {
        var clipboard = LifetimeService.Current.GetClipboard();
        if (clipboard is null)
        {
            return;
        }

        await clipboard.SetTextAsync(Svg);

        // TODO: notification
    }

    [ReactiveCommand]
    private async Task UploadSVGAsync()
    {
        var storage = LifetimeService.Current.GetStorageProvider();
        if (storage is null)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Load an SVG file",
            FileTypeFilter = [new FilePickerFileType("SVG files") { Patterns = ["*.svg"] }],
        });

        if (files is not null && files.Count > 0)
        {
            var path = files[0].Path.LocalPath;
            if (path is not null)
            {
                Svg = await File.ReadAllTextAsync(path, Encoding.UTF8);
            }
        }
    }
}
