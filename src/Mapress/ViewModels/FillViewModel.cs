using System;
using System.Reactive.Linq;
using Mapress.Backend;
using Mapress.Common;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum FillType
{
    Color,
    Pattern,
}

public partial class FillViewModel : ViewModelBase
{
    private static readonly FillType[] _types = [FillType.Color, FillType.Pattern];
    public static FillType[] Types
    {
        get => _types;
    }

    [Reactive] private PatternViewModel? _patternViewModel;

    [Reactive] private Avalonia.Media.Color _color;
    [Reactive] private Fill _data;

    [Reactive] private FillType _type = FillType.Color;
    [Reactive] private bool _isColor;
    [Reactive] private bool _isPattern;

    public FillViewModel(Fill data)
    {
        if (data is Fill.Color color)
        {
            Type = FillType.Color;
            Color = Utils.ToColor(color.V1);
        }
        else if (data is Fill.Pattern pattern)
        {
            Type = FillType.Pattern;
            PatternViewModel = new PatternViewModel(pattern.V1);
        }

        Data = data;

        // TODO: fix
        this.WhenAnyValue(x => x.Type)
            .Subscribe(value =>
            {
                IsColor = value == FillType.Color;
                IsPattern = value == FillType.Pattern;

                PatternViewModel?.Dispose();
                PatternViewModel = null;

                if (IsPattern)
                {
                    PatternViewModel = new PatternViewModel(new Pattern.Svg(
                        """<svg xmlns="http://www.w3.org/2000/svg" version="1.1" width="12" height="12" viewBox="0 0 48 48"><circle cx="24" cy="24" r="22" style="fill:#ffffff;fill-opacity:1;stroke:#000000;stroke-width:4"/></svg>"""
                    , 24, 24, 48, 48));
                }
            });
        this.WhenAnyValue(x => x.Color)
            .Skip(1)
            .Subscribe(_ => UpdateData());

        var patternPipeline = PatternViewModel
            .WhenAnyValue(x => x.Data)
            .Skip(1)
            .Subscribe(_ => UpdateData());

        Disposables.Add(patternPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        PatternViewModel?.Dispose();
    }

    private void UpdateData()
    {
        switch (Type)
        {
            case FillType.Color:
                Data = new Fill.Color(Utils.ToBackendColor(Color));
                break;
            case FillType.Pattern:
                Data = new Fill.Pattern(PatternViewModel!.Data);
                break;
        }
    }
}
