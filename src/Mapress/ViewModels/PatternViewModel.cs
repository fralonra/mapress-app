using System;
using System.Reactive.Linq;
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
    // private static readonly PatternType[] _types = [PatternType.Svg, PatternType.Circle];
    public static PatternType[] Types
    {
        get => _types;
    }

    [Reactive] private Pattern _data;

    [Reactive] private PatternType _type = PatternType.Svg;
    [Reactive] private bool _isCircle;
    [Reactive] private bool _isSvg;

    [Reactive] private string _svg;
    [Reactive] private double _x = 0;
    [Reactive] private double _y = 0;

    public PatternViewModel(Pattern data)
    {
        if (data is Pattern.Circle circle)
        {
            Type = PatternType.Circle;

            Data = new Pattern.Circle(
                circle.Radius,
                new Color(circle.Color.R, circle.Color.G, circle.Color.B, circle.Color.A)
            );
        }
        else if (data is Pattern.Svg svg)
        {
            Type = PatternType.Svg;
            Svg = svg.Source;
            X = svg.X;
            Y = svg.Y;

            Data = new Pattern.Svg(new string(svg.Source), svg.X, svg.Y, svg.Width, svg.Height);
        }

        this.WhenAnyValue(x => x.Type)
            .Subscribe(value =>
            {
                IsCircle = value == PatternType.Circle;
                IsSvg = value == PatternType.Svg;
            });
        this.WhenAnyValue(
                x => x.Svg,
                x => x.X,
                x => x.Y
            )
            .Skip(1)
            .Subscribe(value =>
            {
                if (IsSvg)
                {
                    UpdateData();
                }
            });
    }

    private void UpdateData()
    {
        switch (Type)
        {
            case PatternType.Circle:
                break;
            case PatternType.Svg:
                Data = new Pattern.Svg(Svg, X, Y, 100, 100);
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
        { }
    }
}
