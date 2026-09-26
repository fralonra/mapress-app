using System;
using System.Reactive.Linq;
using Mapress.Backend;
using Mapress.Common;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum StrokeType
{
    Color
}

public partial class StrokeViewModel : ViewModelBase
{
    private static readonly StrokeType[] _types = [StrokeType.Color];
    public static StrokeType[] Types
    {
        get => _types;
    }

    [Reactive] private Avalonia.Media.Color _color;
    [Reactive] private Stroke _data;
    [Reactive] private double _width;

    [Reactive] private StrokeType _type = StrokeType.Color;
    [Reactive] private bool _isColor;

    public StrokeViewModel(Stroke data, double width)
    {
        if (data is Stroke.Color color)
        {
            Type = StrokeType.Color;
            Color = Utils.ToColor(color.V1);
        }

        Data = data;
        Width = width;

        this.WhenAnyValue(x => x.Type)
            .Subscribe(value =>
            {
                IsColor = value == StrokeType.Color;
            });
        this.WhenAnyValue(x => x.Color)
            .Skip(1)
            .Subscribe(_ => UpdateData());
    }

    private void UpdateData()
    {
        switch (Type)
        {
            case StrokeType.Color:
                Data = new Stroke.Color(Utils.ToBackendColor(Color));
                break;
        }
    }
}
