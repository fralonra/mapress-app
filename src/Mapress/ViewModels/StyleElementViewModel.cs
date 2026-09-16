using System;
using Mapress.Backend;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockElementViewModel(BlockElement data) : ViewModelBase
{
    private BlockElement _data = data;
}

public partial class LineElementViewModel(LineElement data) : ViewModelBase
{
    private LineElement _data = data;
}

public partial class PointElementViewModel : ViewModelBase
{
    private PointElement _data;

    [Reactive] private string _svg;
    [Reactive] private double _x = 0;
    [Reactive] private double _y = 0;

    public PointElementViewModel(PointElement data)
    {
        _data = data;

        var pattern = data.GetPattern();
        if (pattern is not Pattern.Svg svg)
        {
            // TODO
            return;
        }

        Svg = svg.Source;
        X = svg.X;
        Y = svg.Y;

        this.WhenAnyValue(x => x.Svg)
            .Subscribe(_ => UpdatePattern());
    }

    private void UpdatePattern()
    {
        _data.SetPattern(new Pattern.Svg(Svg, X, Y, 100, 100));
    }
}